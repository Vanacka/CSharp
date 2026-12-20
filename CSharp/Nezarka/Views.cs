using System.Collections.Generic;
using System.IO;

namespace NezarkaBookstore
{
	public interface IView {
		void Render(TextWriter writer);
	}

	//
	// PageView renders the whole page with, header, menu, content and footer
	// 

	class PageView : IView {
		private readonly IView[] parts;

		public PageView(Customer customer, IView content) {
			parts = new IView[] {
				new HeaderView(),
				new MenuView(customer),
				content,
				new FooterView()
			};
		}

		public void Render(TextWriter writer) {
			foreach (var part in parts) {
				part.Render(writer);
			}
		}
	}

	class HeaderView : IView {
		public void Render(TextWriter w) {
			w.WriteLine("<!DOCTYPE html>");
			w.WriteLine("<html lang=\"en\" xmlns=\"http://www.w3.org/1999/xhtml\">");
			w.WriteLine("<head>");
			w.WriteLine("\t<meta charset=\"utf-8\" />");
			w.WriteLine("\t<title>Nezarka.net: Online Shopping for Books</title>");
			w.WriteLine("</head>");
			w.WriteLine("<body>");
			w.WriteLine("\t<style type=\"text/css\">");
			w.WriteLine("\t\ttable, th, td {");
			w.WriteLine("\t\t\tborder: 1px solid black;");
			w.WriteLine("\t\t\tborder-collapse: collapse;");
			w.WriteLine("\t\t}");
			w.WriteLine("\t\ttable {");
			w.WriteLine("\t\t\tmargin-bottom: 10px;");
			w.WriteLine("\t\t}");
			w.WriteLine("\t\tpre {");
			w.WriteLine("\t\t\tline-height: 70%;");
			w.WriteLine("\t\t}");
			w.WriteLine("\t</style>");
			w.WriteLine("\t<h1><pre>  v,<br />Nezarka.NET: Online Shopping for Books</pre></h1>");
		}
	}

	class MenuView : IView {
		private readonly Customer customer;

		public MenuView(Customer customer) {
			this.customer = customer;
		}

		public void Render(TextWriter w) {
			w.WriteLine("\t" + customer.FirstName + ", here is your menu:");
			w.WriteLine("\t<table>");
			w.WriteLine("\t\t<tr>");
			w.WriteLine("\t\t\t<td><a href=\"/Books\">Books</a></td>");
			w.WriteLine("\t\t\t<td><a href=\"/ShoppingCart\">Cart (" + customer.ShoppingCart.UniqueCount + ")</a></td>");
			w.WriteLine("\t\t</tr>");
			w.WriteLine("\t</table>");
		}
	}

	class FooterView : IView {
		public void Render(TextWriter w) {
			w.WriteLine("</body>");
			w.WriteLine("</html>");
		}
	}
	
	//
	// Unique pages views
	//
	class BookListView : IView {
		private const int BooksPerRow = 3;

		private readonly IList<Book> books;

		public BookListView(IList<Book> books) {
			this.books = books;
		}

		public void Render(TextWriter w) {
			w.WriteLine("\tOur books for you:");
			w.WriteLine("\t<table>");
			for (int i = 0; i < books.Count; i += BooksPerRow) {
				w.WriteLine("\t\t<tr>");
				for (int j = i; j < i + BooksPerRow && j < books.Count; j++) {
					RenderBook(w, books[j]);
				}
				w.WriteLine("\t\t</tr>");
			}
			w.WriteLine("\t</table>");
		}

		private void RenderBook(TextWriter w, Book book) {
			w.WriteLine("\t\t\t<td style=\"padding: 10px;\">");
			w.WriteLine("\t\t\t\t<a href=\"/Books/Detail/" + book.Id + "\">" + book.Title + "</a><br />");
			w.WriteLine("\t\t\t\tAuthor: " + book.Author + "<br />");
			w.WriteLine("\t\t\t\tPrice: " + book.Price + " EUR &lt;<a href=\"/ShoppingCart/Add/" + book.Id + "\">Buy</a>&gt;");
			w.WriteLine("\t\t\t</td>");
		}
	}

	class BookDetailView : IView {
		private readonly Book book;

		public BookDetailView(Book book) {
			this.book = book;
		}

		public void Render(TextWriter w) {
			w.WriteLine("\tBook details:");
			w.WriteLine("\t<h2>" + book.Title + "</h2>");
			w.WriteLine("\t<p style=\"margin-left: 20px\">");
			w.WriteLine("\tAuthor: " + book.Author + "<br />");
			w.WriteLine("\tPrice: " + book.Price + " EUR<br />");
			w.WriteLine("\t</p>");
			w.WriteLine("\t<h3>&lt;<a href=\"/ShoppingCart/Add/" + book.Id + "\">Buy this book</a>&gt;</h3>");
		}
	}

	class CartLine {
		public Book Book { get; }
		public int Count { get; }

		public CartLine(Book book, int count) {
			Book = book;
			Count = count;
		}

		public decimal TotalPrice {
			get { return Count * Book.Price; }
		}
	}

	class ShoppingCartView : IView {
		private readonly IList<CartLine> lines;

		public ShoppingCartView(IList<CartLine> lines) {
			this.lines = lines;
		}

		public void Render(TextWriter w) {
			w.WriteLine("\tYour shopping cart:");
			w.WriteLine("\t<table>");
			w.WriteLine("\t\t<tr>");
			w.WriteLine("\t\t\t<th>Title</th>");
			w.WriteLine("\t\t\t<th>Count</th>");
			w.WriteLine("\t\t\t<th>Price</th>");
			w.WriteLine("\t\t\t<th>Actions</th>");
			w.WriteLine("\t\t</tr>");
			decimal total = 0;
			foreach (var line in lines) {
				RenderLine(w, line);
				total += line.TotalPrice;
			}
			w.WriteLine("\t</table>");
			w.WriteLine("\tTotal price of all items: " + total + " EUR");
		}

		private void RenderLine(TextWriter w, CartLine line) {
			string priceText = line.Count == 1
				? line.Book.Price + " EUR"
				: line.Count + " * " + line.Book.Price + " = " + line.TotalPrice + " EUR";

			w.WriteLine("\t\t<tr>");
			w.WriteLine("\t\t\t<td><a href=\"/Books/Detail/" + line.Book.Id + "\">" + line.Book.Title + "</a></td>");
			w.WriteLine("\t\t\t<td>" + line.Count + "</td>");
			w.WriteLine("\t\t\t<td>" + priceText + "</td>");
			w.WriteLine("\t\t\t<td>&lt;<a href=\"/ShoppingCart/Remove/" + line.Book.Id + "\">Remove</a>&gt;</td>");
			w.WriteLine("\t\t</tr>");
		}
	}

	class EmptyShoppingCartView : IView {
		public void Render(TextWriter w) {
			w.WriteLine("\tYour shopping cart is EMPTY.");
		}
	}
	
	class InvalidRequestView : IView {
		public void Render(TextWriter w) {
			w.WriteLine("<!DOCTYPE html>");
			w.WriteLine("<html lang=\"en\" xmlns=\"http://www.w3.org/1999/xhtml\">");
			w.WriteLine("<head>");
			w.WriteLine("\t<meta charset=\"utf-8\" />");
			w.WriteLine("\t<title>Nezarka.net: Online Shopping for Books</title>");
			w.WriteLine("</head>");
			w.WriteLine("<body>");
			w.WriteLine("<p>Invalid request.</p>");
			w.WriteLine("</body>");
			w.WriteLine("</html>");
		}
	}
}