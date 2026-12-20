using System.Collections.Generic;

namespace NezarkaBookstore
{

	interface IController {
		IView? Handle(Request request, Customer customer);
	}

	class BooksController : IController {
		private readonly ModelStore _store;

		public BooksController(ModelStore store) {
			_store = store;
		}

		public IView? Handle(Request request, Customer customer) {
			switch (request.Action) {
				case "Index" when request.BookId == null:
					return new PageView(customer, new BookListView(_store.GetBooks()));

				case "Detail" when request.BookId != null:
					Book? book = _store.GetBook((int)request.BookId);
					if (book == null) {
						return null;
					}
					return new PageView(customer, new BookDetailView(book));

				default:
					return null;
			}
		}
	}

	class ShoppingCartController : IController {
		private readonly ModelStore _store;

		public ShoppingCartController(ModelStore store) {
			_store = store;
		}

		public IView? Handle(Request request, Customer customer) {
			switch (request.Action) {
				case "Index" when request.BookId == null:
					return ShowCart(customer);

				case "Add" when request.BookId != null:
					if (_store.GetBook((int)request.BookId) == null) {
						return null;
					}
					customer.ShoppingCart.Add((int)request.BookId);
					return ShowCart(customer);

				case "Remove" when request.BookId != null:
					if (!customer.ShoppingCart.Remove((int)request.BookId)) {
						return null;
					}
					return ShowCart(customer);

				default:
					return null;
			}
		}

		private IView ShowCart(Customer customer) {
			var lines = new List<CartLine>();
			foreach (var item in customer.ShoppingCart.Items) {
				lines.Add(new CartLine(_store.GetBook(item.BookId), item.Count));
			}

			IView content;
			if (lines.Count == 0) {
				content = new EmptyShoppingCartView();
			} else {
				content = new ShoppingCartView(lines);
			}
			return new PageView(customer, content);
		}
	}
}