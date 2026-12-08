interface BlockPolicy {
    /** Whether this account may not buy. */
    boolean blocks(Account account);
}
