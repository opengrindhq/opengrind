// A small books service: list, fetch and add a book. The runner's own test of the Express stack.
const express = require('express');
const store = require('./store');

const app = express();
app.use(express.json());

app.get('/books', (req, res) => {
  res.json(store.all());
});

app.get('/books/:id', (req, res) => {
  const book = store.find(Number(req.params.id));
  if (!book) return res.status(404).json({ error: 'not found' });
  res.json(book);
});

app.post('/books', (req, res) => {
  const { title, year } = req.body ?? {};
  if (typeof title !== 'string' || title.trim() === '') return res.status(400).json({ error: 'title is required' });
  res.status(201).json(store.add(title.trim(), year));
});

module.exports = app;
