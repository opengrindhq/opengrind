package com.example.notes;

public record Note(long id, String title, long createdAt, boolean archived) {
    public Note archive() {
        return new Note(id, title, createdAt, true);
    }
}
