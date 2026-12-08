class CombinationIterator {
    private final List<String> combos = new ArrayList<>();
    private int pos = 0;

    public CombinationIterator(String characters, int combinationLength) {
        int n = characters.length(), k = combinationLength;
        int[] picks = new int[k];
        for (int i = 0; i < k; i++) picks[i] = i;
        while (true) {
            StringBuilder sb = new StringBuilder();
            for (int p : picks) sb.append(characters.charAt(p));
            combos.add(sb.toString());
            // Find the rightmost pick that can still move one place right.
            int i = k - 1;
            while (i >= 0 && picks[i] == n - k + i) i--;
            if (i < 0) break;
            picks[i]++;
            for (int j = i + 1; j < k; j++) picks[j] = picks[j - 1] + 1;
        }
    }

    public String next() {
        return combos.get(pos++);
    }

    public boolean hasNext() {
        return pos < combos.size();
    }
}
