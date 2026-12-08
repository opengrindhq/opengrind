/** The limits of one format of the game. */
class Rules {
    final int maxOvers;
    final int wicketsToClose = 10;

    Rules(int maxOvers) {
        this.maxOvers = maxOvers;
    }

    int ballLimit() {
        return maxOvers > 0 ? maxOvers * 6 : -1;
    }
}
