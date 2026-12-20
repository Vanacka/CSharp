using System.Collections.Generic;
using System.IO;

namespace NezarkaBookstore
{
	public class NezarkaApplication
	{
		private TextReader _reader;
		private TextWriter _writer;

		public NezarkaApplication(TextReader reader, TextWriter writer)
		{
			_reader = reader;
			_writer = writer;
		}
		
		public void Run() {
			ModelStore store = ModelStore.LoadFrom(_reader);
			if (store == null) {
				_writer.WriteLine("Data error.");
				return;
			}

			var processor = new RequestProcessor(store);
			string line;
			while ((line = _reader.ReadLine()) != null) {
				IView view = processor.Process(line);
				view.Render(_writer);
				_writer.WriteLine("====");
			}
		}
	}
}
