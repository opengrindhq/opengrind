class Solution {
    public int closestTarget(String[] words, String target, int startIndex) {
        int n = words.length;
        int best = -1;
        for (int i = 0; i < n; i++) {
            if (words[i].equals(target)) {
                int gap = Math.abs(i - startIndex);
                int d = Math.min(gap, n - gap);
                if (best == -1 || d < best) {
                    best = d;
                }
            }
        }
        return best;
    }
}
