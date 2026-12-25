class Solution {
    public int[] maximumBeauty(int[][] items, int[] queries) {
        int[] answer = new int[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int budget = queries[j];
            int best = 0;
            for (int[] item : items) {
                int price = item[0], beauty = item[1];
                if (price <= budget && beauty > best) best = beauty;
            }
            answer[j] = best;
        }
        return answer;
    }
}
