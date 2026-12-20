using System.Collections.Generic;

namespace NezarkaBookstore
{
    public class Request {
        public int CustomerId { get; }
        public string Controller { get; }
        public string Action { get; }
        public int? BookId { get; }

        public Request(int customerId, string controller, string action, int? bookId) {
            CustomerId = customerId;
            Controller = controller;
            Action = action;
            BookId = bookId;
        }
    }
    
    public class RequestParser {
        private const string UrlPrefix = "http://www.nezarka.net/";

        public Request Parse(string line) {
            if (line == null) {
                return null;
            }
            string[] parts = line.Split(' ');
            if (parts.Length != 3 || parts[0] != "GET") {
                return null;
            }

            int customerId;
            if (!TryParseId(parts[1], out customerId)) {
                return null;
            }

            if (!parts[2].StartsWith(UrlPrefix)) {
                return null;
            }
            string[] path = parts[2].Substring(UrlPrefix.Length).Split('/');

            if (path.Length == 1) {
                return new Request(customerId, path[0], "Index", null);
            }
            if (path.Length == 3) {
                int id;
                if (!TryParseId(path[2], out id)) {
                    return null;
                }
                return new Request(customerId, path[0], path[1], id);
            }
            return null;
        }

        private bool TryParseId(string s, out int id) {
            if (!int.TryParse(s, out id)) {
                return false;
            }
            if (id < 0) {
                return false;
            }
            return true;
        }
    }
    
    public class RequestProcessor {
        private readonly ModelStore _store;
        private readonly RequestParser _parser = new RequestParser();
        private readonly Dictionary<string, IController> _controllers;

        public RequestProcessor(ModelStore store) {
            _store = store;
            _controllers = new Dictionary<string, IController> {
                { "Books", new BooksController(store) },
                { "ShoppingCart", new ShoppingCartController(store) }
            };
        }

        public IView Process(string line) {
            Request request = _parser.Parse(line);
            if (request == null) {
                return new InvalidRequestView();
            }

            Customer customer = _store.GetCustomer(request.CustomerId);
            if (customer == null) {
                return new InvalidRequestView();
            }

            IController controller;
            if (!_controllers.TryGetValue(request.Controller, out controller)) {
                return new InvalidRequestView();
            }

            IView view = controller.Handle(request, customer);
            if (view == null) {
                return new InvalidRequestView();
            }
            return view;
        }
    }
}