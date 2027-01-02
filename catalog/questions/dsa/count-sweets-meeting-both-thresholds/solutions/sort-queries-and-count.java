class Solution {
    public int[] countSuitableSweets(int[] sweet, int[] expiry, int[][] queries) {
        int n = sweet.length;
        int[] expirySorted = expiry.clone();
        Arrays.sort(expirySorted);
        Integer[] bySweet = new Integer[n];
        for (int i = 0; i < n; i++) {
            bySweet[i] = i;
        }
        Arrays.sort(bySweet, (a, b) -> Integer.compare(sweet[b.intValue()], sweet[a.intValue()]));
        Integer[] queryOrder = new Integer[queries.length];
        for (int j = 0; j < queries.length; j++) {
            queryOrder[j] = j;
        }
        Arrays.sort(queryOrder, (a, b) -> Integer.compare(queries[b.intValue()][0], queries[a.intValue()][0]));
        int[] tree = new int[n + 1];
        int[] answers = new int[queries.length];
        int added = 0;
        int p = 0;
        for (int j : queryOrder) {
            int x = queries[j][0];
            int y = queries[j][1];
            while (p < n && sweet[bySweet[p].intValue()] >= x) {
                for (int i = lowerBound(expirySorted, expiry[bySweet[p].intValue()]) + 1; i <= n; i += i & -i) {
                    tree[i]++;
                }
                added++;
                p++;
            }
            int upTo = upperBound(expirySorted, y);
            int atOrBelow = 0;
            for (int i = upTo; i > 0; i -= i & -i) {
                atOrBelow += tree[i];
            }
            answers[j] = added - atOrBelow;
        }
        return answers;
    }

    private static int lowerBound(int[] a, int v) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] < v) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    private static int upperBound(int[] a, int v) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= v) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
