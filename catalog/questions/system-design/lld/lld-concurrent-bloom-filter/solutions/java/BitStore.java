/** The bits, packed 8 to a word. A real one sets a word with compare-and-set; here a changed word counts one retry. */
class BitStore {
    private final int[] words;
    private int retried = 0;

    BitStore(int bits) {
        words = new int[(bits + 7) / 8];
    }

    int get(int word) {
        return words[word];
    }

    boolean has(int position) {
        return ((words[position / 8] >> (position % 8)) & 1) == 1;
    }

    int setBits(int word, int mask, int seen) {
        int current = words[word];
        if ((current & mask) == mask) {
            return 0;
        }
        if (current != seen) {
            retried++;
        }
        words[word] = current | mask;
        return Integer.bitCount(mask & ~current);
    }

    int countSet() {
        int total = 0;
        for (int w : words) {
            total += Integer.bitCount(w);
        }
        return total;
    }

    int retries() {
        return retried;
    }
}
