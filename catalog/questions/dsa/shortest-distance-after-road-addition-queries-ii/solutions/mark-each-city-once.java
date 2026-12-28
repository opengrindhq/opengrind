class Solution {
    public int[] shortestDistanceAfterQueries(int n, int[][] queries) {
        // nextFree[c] is c while no road skips city c; once one does, it points further along.
        int[] nextFree = new int[n + 1];
        for (int c = 0; c <= n; c++) {
            nextFree[c] = c;
        }
        int skipped = 0;
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int u = queries[i][0], v = queries[i][1];
            int first = u + 1;
            int found = find(nextFree, first);
            while (found < v) {
                int city = found;
                nextFree[city] = city + 1;
                skipped++;
                found = find(nextFree, city + 1);
            }
            answer[i] = n - 1 - skipped;
        }
        return answer;
    }

    private static int find(int[] nextFree, int at) {
        while (nextFree[at] != at) {
            // Shorten the way for later visits, then take the jump.
            nextFree[at] = nextFree[nextFree[at]];
            at = nextFree[at];
        }
        return at;
    }
}
