class Solution {
    public int[] maximumBeauty(int[][] items, int[] queries) {
        Arrays.sort(items, (a, b) -> Integer.compare(a[0], b[0]));
        int n = items.length;
        // bestSoFar[i] is the highest beauty among items 0 to i, in price order.
        int[] bestSoFar = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            int beauty = items[i][1];
            top = Math.max(top, beauty);
            bestSoFar[i] = top;
        }
        int[] answer = new int[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int budget = queries[j];
            // Find how many items the budget can buy. The count is always between lo and hi.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                int price = items[mid][0];
                if (price <= budget) {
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
