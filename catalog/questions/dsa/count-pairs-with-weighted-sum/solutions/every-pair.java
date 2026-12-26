class Solution {
    public long countPairsWithWeightedSum(int[] values, int x, int y, int total) {
        int n = values.length;
        long count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int earlier = values[i];
                int later = values[j];
                int pairSum = earlier * x + later * y;
                if (pairSum == total) count += 1;
            }
        }
        return count;
    }
}
