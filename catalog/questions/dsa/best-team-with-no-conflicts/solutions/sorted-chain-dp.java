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
        for (int p = 0; p < n; p++) {
            int i = order[p];
            int top = 0;
            for (int q = 0; q < p; q++) {
                int j = order[q];
                if (scores[j] <= scores[i]) top = Math.max(top, best[q]);
            }
            best[p] = scores[i] + top;
            answer = Math.max(answer, best[p]);
        }
        return answer;
    }
}
