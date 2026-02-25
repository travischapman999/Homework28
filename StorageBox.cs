using System;
using System.Collections.Generic;
using System.Text;

namespace Storage
{
	public class StorageBox<T>
	{
		private T Item {  get; set; }
		public void Store(T item)
		{
			Item = item; 
		}
		public T Retrieve()
		{
			return Item; 
		}
	}
}
