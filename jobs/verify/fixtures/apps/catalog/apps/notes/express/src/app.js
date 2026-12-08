const express = require('express');
const { NoteService } = require('./notes');

function makeApp() {
  const app = express();
  const service = new NoteService();
  app.use(express.json());

  app.post('/api/notes', (req, res) => {
    try {
      res.status(201).json(service.create(req.body.title));
    } catch (e) {
      res.status(400).json({ error: e.message });
    }
  });

  app.get('/api/notes', (req, res) => {
    res.json(service.list());
  });

  app.post('/api/notes/:id/archive', (req, res) => {
    const note = service.archive(Number(req.params.id));
    if (!note) return res.status(404).json({ error: 'not found' });
    return res.json(note);
  });

  return app;
}

module.exports = { makeApp };
