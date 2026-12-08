class NoteService {
  constructor() {
    this.notes = [];
    this.nextId = 1;
    this.clock = 0;
  }

  create(title) {
    if (typeof title !== 'string' || title.trim() === '') {
      throw new Error('title is required');
    }
    const note = { id: this.nextId++, title: title.trim(), createdAt: this.clock++, archived: false };
    this.notes.push(note);
    return { ...note };
  }

  list() {
    return this.notes.map((n) => ({ ...n })).sort((a, b) => b.createdAt - a.createdAt);
  }

  archive(id) {
    const note = this.notes.find((n) => n.id === id);
    if (!note) return null;
    note.archived = true;
    return { ...note };
  }
}

module.exports = { NoteService };
