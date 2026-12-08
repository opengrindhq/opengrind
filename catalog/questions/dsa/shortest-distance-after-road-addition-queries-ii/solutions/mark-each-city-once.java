class Solution {
    public int[] shortestDistanceAfterQueries(int n, int[][] queries) {
        int[] nextFree = new int[n + 1];
        for (int i = 0; i <= n; i++) {
            nextFree[i] = i;
        }
        int[] answer = new int[queries.length];
        int skipped = 0;
        for (int i = 0; i < queries.length; i++) {
            int v = queries[i][1];
            int x = findFree(nextFree, queries[i][0] + 1);
            while (x < v) {
                skipped++;
                nextFree[x] = x + 1;
                x = findFree(nextFree, x + 1);
            }
            answer[i] = n - 1 - skipped;
        }
        return answer;
    }

    private static int findFree(int[] nextFree, int x) {
        while (nextFree[x] != x) {
            nextFree[x] = nextFree[nextFree[x]];
            x = nextFree[x];
        }
        return x;
    }
}
