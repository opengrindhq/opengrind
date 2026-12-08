class Solution {
    public int[] smallestPrefixWithKPrimes(int[][] queries) {
        int limit = 1;
        for (int[] q : queries) limit = Math.max(limit, q[1]);
        boolean[] composite = new boolean[limit + 1];
        composite[0] = true;
        composite[1] = true;
        for (int i = 2; (long) i * i <= limit; i++)
            if (!composite[i])
                for (int j = i * i; j <= limit; j += i) composite[j] = true;
        int[] count = new int[limit + 1];
        for (int x = 1; x <= limit; x++) count[x] = count[x - 1] + (composite[x] ? 0 : 1);
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int a = queries[i][0], b = queries[i][1], k = queries[i][2];
            int target = count[a - 1] + k;
            answers[i] = target > count[b] ? -1 : lowerBound(count, target);
        }
        return answers;
    }

    private int lowerBound(int[] arr, int target) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (arr[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
