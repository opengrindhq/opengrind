class CombinationIterator {
    private final String characters;
    private final int k;
    private String last = "";

    public CombinationIterator(String characters, int combinationLength) {
        this.characters = characters;
        this.k = combinationLength;
    }

    // The smallest combination after the last one returned, found by checking every subset.
    private String following() {
        int n = characters.length();
        String best = null;
        for (int mask = 0; mask < 1 << n; mask++) {
            if (Integer.bitCount(mask) != k) continue;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < n; i++)
                if ((mask >> i & 1) == 1) sb.append(characters.charAt(i));
            String s = sb.toString();
            if (s.compareTo(last) > 0 && (best == null || s.compareTo(best) < 0)) best = s;
        }
        return best;
    }

    public String next() {
        last = following();
        return last;
    }

    public boolean hasNext() {
        return following() != null;
    }
}
