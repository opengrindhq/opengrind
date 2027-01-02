import java.util.HashSet;
import java.util.Set;

class Solution {
    public long maximumSum(int[] nums) {
        int n = nums.length;
        // Every square a product of two positions could be.
        Set<Integer> squares = new HashSet<>();
        for (int r = 1; r <= n; r++) squares.add(r * r);
        long best = 0;
        int[] products = new int[n];
        for (int i = 1; i <= n; i++) {
            // products[j - 1] is i * j, for every position j.
            for (int j = 1; j <= n; j++) products[j - 1] = i * j;
            long total = 0;
            for (int j = 1; j <= n; j++) {
                if (squares.contains(products[j - 1])) total += nums[j - 1];
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
