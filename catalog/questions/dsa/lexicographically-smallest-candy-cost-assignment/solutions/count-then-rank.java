class Solution {
    public int[] candyCosts(int m, int[][] triples) {
        long[] diff = new long[m + 2];
        for (int[] t : triples) {
            int left = t[0], right = t[1], x = t[2];
            diff[left] += x;
            int after = right + 1;  // the first candy past the triple
            diff[after] -= x;
        }
        long[] count = new long[m + 1];
        long total = 0;
        for (int candy = 1; candy <= m; candy++) {
            total += diff[candy];
            count[candy] = total;
        }
        Integer[] order = new Integer[m];
        for (int i = 0; i < m; i++) order[i] = i + 1;
        // Most bought first, and the lower number first when two are bought equally often.
        Arrays.sort(order, (a, b) -> count[a] != count[b] ? Long.compare(count[b], count[a]) : Integer.compare(a, b));
        int[] answer = new int[m];
        for (int cost = 1; cost <= m; cost++) {
            int candy = order[cost - 1];
            answer[candy - 1] = cost;
        }
        return answer;
    }
}
