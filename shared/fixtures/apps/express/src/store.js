// Books kept in memory, seeded with two.
const books = [
  { id: 1, title: 'The Quiet Harbour', year: 2011 },
  { id: 2, title: 'Notes on Rivers', year: 1998 },
];

exports.all = () => books.slice();
exports.find = (id) => books.find((book) => book.id === id);
exports.add = (title, year) => {
  const book = { id: books.length + 1, title, year: year ?? null };
  books.push(book);
  return book;
};
