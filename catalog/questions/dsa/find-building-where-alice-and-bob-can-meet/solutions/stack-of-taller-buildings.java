class Solution {
    public int[] leftmostBuildingQueries(int[] heights, int[][] queries) {
        int n = heights.length;
        int q = queries.length;
        int[] answers = new int[q];
        Arrays.fill(answers, -1);
        // waiting[i] holds {query index, bar} for queries whose later building is i and that need a taller building after it.
        List<List<int[]>> waiting = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            waiting.add(new ArrayList<>());
        }
        for (int qi = 0; qi < q; qi++) {
            int a = queries[qi][0], b = queries[qi][1];
            if (a > b) {
                int t = a;
                a = b;
                b = t;
            }
            if (a == b || heights[a] < heights[b]) {
                answers[qi] = b;
            } else {
                waiting.get(b).add(new int[] {qi, heights[a]});
            }
        }
        // Records of the sweep: negated heights increase from bottom to top, with their building indexes alongside.
        int[] negHeights = new int[n];
        int[] recordIndex = new int[n];
        int size = 0;
        for (int i = n - 1; i >= 0; i--) {
            for (int[] item : waiting.get(i)) {
                int bar = -item[1];
                int lo = 0, hi = size;
                while (lo < hi) {
                    int mid = (lo + hi) / 2;
                    if (negHeights[mid] < bar) {
                        lo = mid + 1;
                    } else {
                        hi = mid;
                    }
                }
                int p = lo;
                int nearest = p > 0 ? recordIndex[p - 1] : -1;
                answers[item[0]] = nearest;
            }
            while (size > 0 && -negHeights[size - 1] <= heights[i]) {
                size--;
            }
            negHeights[size] = -heights[i];
            recordIndex[size] = i;
            size++;
        }
        return answers;
    }
}
