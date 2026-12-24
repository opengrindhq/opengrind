class Solution {
    public int maxEnvelopes(int[][] envelopes) {
        int[][] ordered = envelopes.clone();
        Arrays.sort(ordered, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(b[1], a[1]));
        int n = ordered.length;
        // best[i] is the size of the largest nest whose outermost envelope is ordered[i].
        int[] best = new int[n];
        int answer = 0;
        for (int i = 0; i < n; i++) {
            int w = ordered[i][0], h = ordered[i][1];
            int inside = 0; // the largest nest that fits inside this envelope
            for (int j = 0; j < i; j++) {
                if (ordered[j][0] < w && ordered[j][1] < h) {
                    inside = Math.max(inside, best[j]);
                }
            }
            best[i] = inside + 1;
            answer = Math.max(answer, best[i]);
        }
        return answer;
    }
}
