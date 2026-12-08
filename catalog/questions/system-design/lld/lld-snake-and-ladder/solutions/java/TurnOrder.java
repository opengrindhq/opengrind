/** Says whose turn it is, and who goes next after a roll. */
class TurnOrder {
    /** Extra turns one player may have in a row. */
    static final int MAX_EXTRA = 2;

    private final int count;
    private int index = 0;
    private int extraOn = 0;
    private int streak = 0;

    TurnOrder(int count) {
        this.count = count;
    }

    int current() {
        return index;
    }

    void setExtraOn(int total) {
        extraOn = total;
    }

    void advance(int steps) {
        if (extraOn > 0 && steps == extraOn && streak < MAX_EXTRA) {
            streak++;
            return;
        }
        streak = 0;
        index = (index + 1) % count;
    }
}
