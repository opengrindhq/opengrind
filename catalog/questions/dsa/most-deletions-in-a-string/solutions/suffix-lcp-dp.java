class Solution {
    public int maxDeleteOperations(String s) {
        int n = s.length();
        int[] best = new int[n]; // best[i]: the most operations for the letters from place i on
        int[] below = new int[n + 1]; // the row of match for place i + 1
        for (int i = n - 1; i >= 0; i--) {
            int[] match = new int[n + 1]; // match[j]: how many letters in a row are the same from i and from j
            for (int j = i + 1; j < n; j++) {
                if (s.charAt(i) == s.charAt(j)) {
                    int after = below[j + 1];
                    int same = 1 + after;
                    match[j] = same;
                }
            }
            best[i] = 1; // delete everything from place i on
            for (int size = 1; size <= (n - i) / 2; size++) {
                int rest = i + size;
                if (match[rest] >= size) {
                    int total = 1 + best[rest];
                    best[i] = Math.max(best[i], total);
                }
            }
            below = match;
        }
        return best[0];
    }
}
