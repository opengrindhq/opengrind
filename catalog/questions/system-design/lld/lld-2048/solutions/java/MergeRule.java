interface MergeRule {
    /** Whether this value may be a tile. */
    boolean isTile(int value);

    /** Whether two tiles that meet merge. */
    boolean merges(int a, int b);

    /** The tile two merging tiles become. */
    int result(int a, int b);
}
