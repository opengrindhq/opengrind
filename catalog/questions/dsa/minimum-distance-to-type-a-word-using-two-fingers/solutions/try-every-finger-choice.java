class Solution {
    private static final char FREE = '-'; // a finger that is not on any key yet
    private String word;

    public int minimumDistance(String word) {
        this.word = word;
        return cheapest(1, word.charAt(0), FREE);
    }

    private int gap(char a, char b) {
        if (a == FREE) return 0; // the first key press costs nothing
        int x = a - 'A', y = b - 'A';
        return Math.abs(x / 6 - y / 6) + Math.abs(x % 6 - y % 6);
    }

    private int cheapest(int i, char last, char other) {
        // One finger rests on `last`, the letter just typed. The other finger rests on `other`.
        if (i == word.length()) return 0;
        char key = word.charAt(i);
        char mover = last; // the finger that typed the letter before moves on
        int move = gap(mover, key);
        int keep = move + cheapest(i + 1, key, other);
        mover = other; // or the other finger moves, and `last` is where a finger stays behind
        move = gap(mover, key);
        int swap = move + cheapest(i + 1, key, last);
        int result = Math.min(keep, swap);
        return result;
    }
}
