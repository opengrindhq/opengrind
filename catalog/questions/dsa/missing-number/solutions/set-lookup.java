import java.util.HashSet;

class Solution {
    public int missingNumber(int[] nums) {
        HashSet<Integer> seen = new HashSet<>(); // every value the list holds
        for (int x : nums) {
            seen.add(x);
        }
        for (int v = 0; v <= nums.length; v++) { // every value from 0 to n
            if (!seen.contains(v)) {
                return v;
            }
        }
        return -1; // not reached: one value from 0 to n is always missing
    }
}
