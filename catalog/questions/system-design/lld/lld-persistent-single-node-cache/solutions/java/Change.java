/** One record of the disk: a put or a removal. */
class Change {
    static final String PUT = "put";
    static final String REMOVE = "remove";

    final String op;
    final String key;
    final String value;
    final long expiresAt;

    Change(String op, String key, String value, long expiresAt) {
        this.op = op;
        this.key = key;
        this.value = value;
        this.expiresAt = expiresAt;
    }

    static Change put(String key, String value, long expiresAt) {
        return new Change(PUT, key, value, expiresAt);
    }

    static Change remove(String key) {
        return new Change(REMOVE, key, "", Entry.NEVER);
    }
}
