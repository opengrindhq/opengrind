interface Condition {
    /** Whether this rule's detail holds for the request. */
    boolean holds(Request request);
}
