class Solution {
    public int[] candyCosts(int m, int[][] triples) {
        long[] count = new long[m + 1];
        for (int[] t : triples) {
            int left = t[0], right = t[1], x = t[2];
            for (int candy = left; candy <= right; candy++) {
                count[candy] += x;
            }
        }
        Integer[] order = new Integer[m];
        for (int i = 0; i < m; i++) order[i] = i + 1;
        // Most bought first, and the lower number first when two are bought equally often.
        Arrays.sort(order, (a, b) -> count[a] != count[b] ? Long.compare(count[b], count[a]) : Integer.compare(a, b));
        int[] answer = new int[m];
        for (int cost = 1; cost <= m; cost++) {
            int pick = order[cost - 1];
            long times = count[pick];  // how often this candy is bought
            answer[pick - 1] = cost;
        }
        return answer;
    }
}
