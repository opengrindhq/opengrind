class Solution {
    public boolean[] canEat(int[] candiesCount, int[][] queries) {
        long[] prefix = new long[candiesCount.length + 1];
        for (int i = 0; i < candiesCount.length; i++) {
            prefix[i + 1] = prefix[i] + candiesCount[i];
        }
        boolean[] answer = new boolean[queries.length];
        for (int q = 0; q < queries.length; q++) {
            long day = queries[q][1], cap = queries[q][2];
            long first = prefix[queries[q][0]];
            long last = prefix[queries[q][0] + 1] - 1;
            answer[q] = day <= last && first <= (day + 1) * cap - 1;
        }
        return answer;
    }
}
