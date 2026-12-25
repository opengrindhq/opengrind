class Solution {
    private boolean fits(String made, String other) {
        int k = 0;
        for (char c : other.toCharArray()) {
            if (k < made.length() && made.charAt(k) == c) k++;
        }
        return k == made.length();
    }

    public int findLUSlength(String a, String b) {
        int best = -1;
        String[][] orders = {{a, b}, {b, a}};
        for (String[] order : orders) {
            String word = order[0], other = order[1];
            // Bit i of mask says whether letter i of word is kept.
            for (long mask = 1; mask < (1L << word.length()); mask++) {
                StringBuilder letters = new StringBuilder();
                for (int i = 0; i < word.length(); i++) {
                    if ((mask >> i & 1) == 1) letters.append(word.charAt(i));
                }
                String made = letters.toString();
                int size = made.length();
                boolean shared = fits(made, other);
                if (!shared) best = Math.max(best, size);
            }
        }
        return best;
    }
}
