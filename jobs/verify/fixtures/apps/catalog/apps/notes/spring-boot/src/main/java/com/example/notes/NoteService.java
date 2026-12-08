package com.example.notes;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.NoSuchElementException;
import org.springframework.stereotype.Service;

@Service
public class NoteService {
    private final List<Note> notes = new ArrayList<>();
    private long nextId = 1;
    private long clock = 0;

    public synchronized Note create(String title) {
        if (title == null || title.trim().isEmpty()) {
            throw new IllegalArgumentException("title is required");
        }
        Note note = new Note(nextId++, title.trim(), clock++, false);
        notes.add(note);
        return note;
    }

    public synchronized List<Note> list() {
        List<Note> out = new ArrayList<>(notes);
        out.sort(Comparator.comparingLong(Note::createdAt).reversed());
        return out;
    }

    public synchronized Note archive(long id) {
        for (int i = 0; i < notes.size(); i++) {
            if (notes.get(i).id() == id) {
                Note done = notes.get(i).archive();
                notes.set(i, done);
                return done;
            }
        }
        throw new NoSuchElementException("no note " + id);
    }
}
