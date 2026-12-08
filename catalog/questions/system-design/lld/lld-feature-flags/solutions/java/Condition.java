interface Condition {
    /** Whether the request meets this condition. */
    boolean test(Context context);
}
