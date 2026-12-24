import java.util.*;

class Solution {
    public int maximumProduct(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        int right = values[n - 1] * values[n - 2] * values[n - 3]; // the three largest
        int both = values[0] * values[1] * values[n - 1];          // the two smallest, possibly both negative, with the largest
        return Math.max(right, both);
    }
}
