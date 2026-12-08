class Solution {
    public int[] maximumBeauty(int[][] items, int[] queries) {
        Arrays.sort(items, (a, b) -> Integer.compare(a[0], b[0]));
        int n = items.length;
        int[] prices = new int[n];
        int[] bestSoFar = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            prices[i] = items[i][0];
            top = Math.max(top, items[i][1]);
            bestSoFar[i] = top;
        }
        int[] answer = new int[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (prices[mid] <= queries[j]) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            answer[j] = lo > 0 ? bestSoFar[lo - 1] : 0;
        }
        return answer;
    }
}
