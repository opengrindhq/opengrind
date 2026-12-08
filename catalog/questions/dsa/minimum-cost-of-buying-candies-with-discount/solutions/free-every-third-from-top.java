class Solution {
    public int minimumCost(int[] cost) {
        int[] ordered = cost.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        int total = 0;
        for (int i = 0; i < n; i++) {
            // Position from the top of the sorted list: every third one, counting from the top, is free.
            if ((n - 1 - i) % 3 != 2) {
                total += ordered[i];
            }
        }
        return total;
    }
}
