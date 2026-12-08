/** How many parts of the mix each of the two sources gets. */
class Ratio {
    final int first;
    final int second;

    Ratio(int first, int second) {
        this.first = first;
        this.second = second;
    }

    /** True when the first source is due: it is no further ahead of its share than the second. */
    boolean firstIsDue(int takenFirst, int takenSecond) {
        return (long) takenFirst * second <= (long) takenSecond * first;
    }
}
