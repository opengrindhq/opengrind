class Solution {
    private List<String> words;
    private List<Integer> flags;
    private int best;

    public int maxLength(String[] arr) {
        // Keep the words that repeat no letter, each with its letters as one flag per bit.
        words = new ArrayList<>();
        flags = new ArrayList<>();
        for (String w : arr) {
            int bits = 0;
            boolean ok = true;
            for (int i = 0; i < w.length(); i++) {
                int bit = 1 << (w.charAt(i) - 'a');
                if ((bits & bit) != 0) {
                    ok = false;
                    break;
                }
                bits |= bit;
            }
            if (ok) {
                words.add(w);
                flags.add(bits);
            }
        }
        best = 0;
        search(0, 0, 0);
        return best;
    }

    private void search(int start, int used, int total) {
        best = Math.max(best, total);
        for (int j = start; j < words.size(); j++) {
            int bits = flags.get(j);
            int length = words.get(j).length();
            int joined = total + length;
            int clash = used & bits; // the letters this word shares with the words taken
            if (clash == 0) search(j + 1, used | bits, joined);
        }
    }
}
