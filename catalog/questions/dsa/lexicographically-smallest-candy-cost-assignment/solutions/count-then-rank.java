class Solution {
    public int[] candyCosts(int m, int[][] triples) {
        long[] diff = new long[m + 2];
        for (int[] t : triples) {
            diff[t[0]] += t[2];
            diff[t[1] + 1] -= t[2];
        }
        long[] count = new long[m];
        long running = 0;
        for (int i = 1; i <= m; i++) {
            running += diff[i];
            count[i - 1] = running;
        }
        Integer[] order = new Integer[m];
        for (int i = 0; i < m; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> count[a] != count[b] ? Long.compare(count[b], count[a]) : Integer.compare(a, b));
        int[] answer = new int[m];
        for (int r = 0; r < m; r++) answer[order[r]] = r + 1;
        return answer;
    }
}
