import itertools
import threading


class NoteService:
    def __init__(self):
        self._notes = []
        self._ids = itertools.count(1)
        self._clock = itertools.count()
        self._lock = threading.Lock()

    def create(self, title):
        if title is None or not title.strip():
            raise ValueError("title is required")
        with self._lock:
            note = {"id": next(self._ids), "title": title.strip(), "createdAt": next(self._clock), "archived": False}
            self._notes.append(note)
            return dict(note)

    def list(self):
        with self._lock:
            return sorted((dict(n) for n in self._notes), key=lambda n: n["createdAt"], reverse=True)

    def archive(self, note_id):
        with self._lock:
            for note in self._notes:
                if note["id"] == note_id:
                    note["archived"] = True
                    return dict(note)
        raise KeyError(note_id)


service = NoteService()
