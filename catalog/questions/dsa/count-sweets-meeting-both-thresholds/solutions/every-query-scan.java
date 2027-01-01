class Solution {
    public int[] countSuitableSweets(int[] sweet, int[] expiry, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int x = queries[j][0];
            int y = queries[j][1];
            int count = 0;
            for (int i = 0; i < sweet.length; i++) {
                if (sweet[i] >= x && expiry[i] > y) {
                    count++;
                }
            }
            answers[j] = count;
        }
        return answers;
    }
}
