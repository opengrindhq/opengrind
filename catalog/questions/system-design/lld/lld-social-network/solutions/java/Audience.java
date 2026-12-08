interface Audience {
    /** Whether this viewer may see a post by this author. */
    boolean allows(User viewer, User author);
}
