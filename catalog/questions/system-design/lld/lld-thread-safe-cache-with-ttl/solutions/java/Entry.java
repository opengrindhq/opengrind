class Entry {
    final String key;
    final String value;
    final long expiresAt;
    long lastUsed;

    Entry(String key, String value, long expiresAt, long lastUsed) {
        this.key = key;
        this.value = value;
        this.expiresAt = expiresAt;
        this.lastUsed = lastUsed;
    }

    boolean live(long now) {
        return now < expiresAt;
    }
}
