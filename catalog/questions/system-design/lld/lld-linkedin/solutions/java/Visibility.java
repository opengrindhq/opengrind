interface Visibility {
    /** Whether the viewer may look at the owner's profile. */
    boolean allows(String viewer, String owner, Relationships relationships);

    /** The rule with this name, or null if there is none. */
    static Visibility named(String level) {
        if (level.equals("public")) {
            return new Anyone();
        }
        if (level.equals("connections")) {
            return new ConnectionsOnly();
        }
        if (level.equals("private")) {
            return new OnlyMe();
        }
        return null;
    }
}
