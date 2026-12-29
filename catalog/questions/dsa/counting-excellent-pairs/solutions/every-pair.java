class Solution {
    public long countExcellentPairs(int[] nums, int k) {
        int[] values = java.util.Arrays.stream(nums).distinct().sorted().toArray();
        long total = 0;
        for (int i = 0; i < values.length; i++) {
            for (int j = 0; j < values.length; j++) {
                int a = values[i];
                int b = values[j];
                int either = a | b;
                int both = a & b;
                int eitherOnes = Integer.bitCount(either);
                int bothOnes = Integer.bitCount(both);
                int score = eitherOnes + bothOnes;
                if (score >= k) {
                    total++;
                }
            }
        }
        return total;
    }
}
