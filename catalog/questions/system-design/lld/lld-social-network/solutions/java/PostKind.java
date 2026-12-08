interface PostKind {
    /** Whether this content is acceptable for the kind. */
    boolean valid(String content);

    /** The line that shows a post of this kind. */
    String describe(String content);
}
