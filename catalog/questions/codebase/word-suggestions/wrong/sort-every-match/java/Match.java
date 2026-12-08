/** A word that matches what was typed, with how many times it has been searched. */
final class Match {
    final String word;
    final int count;

    Match(String word, int count) {
        this.word = word;
        this.count = count;
    }

    @Override
    public String toString() {
        return word + " " + count;
    }
}
