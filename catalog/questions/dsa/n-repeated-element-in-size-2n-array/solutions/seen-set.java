import java.util.HashSet;

class Solution {
    public int repeatedNTimes(int[] nums) {
        HashSet<Integer> seen = new HashSet<>(); // every value passed so far
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            if (seen.contains(x)) return x;
            seen.add(x);
        }
        return -1;
    }
}
