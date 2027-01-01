class Solution {
    public long countDistributions(int n) {
        if (n < 3) return 0;
        long count = (long) (n - 1) * (n - 2) / 2;
        int high = (n - 1) / 2;
        for (int pair = 1; pair <= high; pair++) {
            int third = n - 2 * pair;
            if (third < pair) count -= 3;
            else if (third == pair) count -= 1;
        }
        return count;
    }
}
