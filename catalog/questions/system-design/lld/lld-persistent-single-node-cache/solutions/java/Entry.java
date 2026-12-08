/** One value and the minute it expires. */
class Entry {
    /** An expiry minute that never comes. */
    static final long NEVER = -1;

    final String value;
    final long expiresAt;

    Entry(String value, long expiresAt) {
        this.value = value;
        this.expiresAt = expiresAt;
    }

    boolean isLive(long now) {
        return expiresAt == NEVER || now < expiresAt;
    }
}
