/** One player's line on the board: their best score, and when they first reached it. */
final class Entry {
    static final int MIN_SCORE = -1_000_000_000;
    static final int MAX_SCORE = 1_000_000_000;

    final String name;
    int score;      // the player's best score so far
    long reached;   // the number of the submission that set it

    Entry(String name, int score, long reached) {
        this.name = name;
        this.score = score;
        this.reached = reached;
    }

    /** Scores are integers from MIN_SCORE to MAX_SCORE. Anything else is a client bug and is dropped. */
    static boolean isValidScore(int score) {
        return score >= MIN_SCORE && score <= MAX_SCORE;
    }

    /** How the entry reads in a listing: the id, a space, the score. */
    String show() {
        return name + " " + score;
    }

    @Override
    public String toString() {
        return "Entry(" + name + ", " + score + ", reached=" + reached + ")";
    }
}
