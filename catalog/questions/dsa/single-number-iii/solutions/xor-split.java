class Solution {
    public int[] singleNumber(int[] nums) {
        int total = 0;
        for (int x : nums) total ^= x;
        int low = total & -total;
        int first = 0;
        for (int x : nums) {
            if ((x & low) != 0) first ^= x;
        }
        return new int[] {first, total ^ first};
    }
}
