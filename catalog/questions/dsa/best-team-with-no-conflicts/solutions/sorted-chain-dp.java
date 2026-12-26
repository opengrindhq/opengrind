class Solution {
    public int bestTeamScore(int[] scores, int[] ages) {
        int n = scores.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> ages[a] != ages[b]
            ? Integer.compare(ages[a], ages[b])
            : Integer.compare(scores[a], scores[b]));
        int[] best = new int[n];
        int answer = 0;
        for (int pos = 0; pos < n; pos++) {
            int i = order[pos];
            int score = scores[i];
            int top = 0;
            for (int prev = 0; prev < pos; prev++) {
                int j = order[prev];
                // The last player so far has the highest score, so not falling below it means no clash at all.
                if (scores[j] <= score) top = Math.max(top, best[prev]);
            }
            best[pos] = score + top;
            answer = Math.max(answer, best[pos]);
        }
        return answer;
    }
}
