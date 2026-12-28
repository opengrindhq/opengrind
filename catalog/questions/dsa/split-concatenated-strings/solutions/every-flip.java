class Solution {
    public String splitLoopMax(String[] strings) {
        int n = strings.length;
        String best = "";
        // Bit k of flips says whether piece k is flipped.
        for (long flips = 0; flips < (1L << n); flips++) {
            StringBuilder ring = new StringBuilder();
            for (int k = 0; k < n; k++) {
                boolean flipped = (flips >> k & 1) == 1;
                ring.append(flipped ? reversed(strings[k]) : strings[k]);
            }
            String loop = ring.toString();
            // The largest line from this ring: every cut, read both ways round.
            String top = "";
            for (String text : new String[] {loop, reversed(loop)}) {
                for (int j = 0; j < text.length(); j++) {
                    String cand = text.substring(j) + text.substring(0, j);
                    if (cand.compareTo(top) > 0) top = cand;
                }
            }
            if (top.compareTo(best) > 0) best = top;
        }
        return best;
    }

    private static String reversed(String s) {
        return new StringBuilder(s).reverse().toString();
    }
}
