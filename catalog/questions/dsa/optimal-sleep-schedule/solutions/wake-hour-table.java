class Solution {
    public int maxGoodWakeups(int hours, int low, int high, int[] sleeps) {
        int[] best = new int[hours];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int a : sleeps) {
            int[] next = new int[hours];
            Arrays.fill(next, -1);
            for (int w = 0; w < hours; w++) {
                if (best[w] < 0) continue;
                for (int s : new int[]{a, a - 1}) {
                    int nw = (w + s) % hours;
                    int gain = (nw >= low && nw <= high) ? 1 : 0;
                    next[nw] = Math.max(next[nw], best[w] + gain);
                }
            }
            best = next;
        }
        int answer = 0;
        for (int v : best) answer = Math.max(answer, v);
        return answer;
    }
}
