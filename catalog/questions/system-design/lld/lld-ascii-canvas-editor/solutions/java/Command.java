interface Command {
    void apply(Canvas canvas);

    void revert(Canvas canvas);
}
