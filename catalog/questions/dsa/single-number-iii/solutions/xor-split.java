class Solution {
    public int[] singleNumber(int[] nums) {
        int total = 0;
        for (int value : nums) {
            total ^= value; // a pair cancels itself out
        }
        int low = total & -total; // the lowest place where the two singles differ
        int first = 0;
        for (int value : nums) {
            if ((value & low) != 0) {
                first ^= value; // only the group that has the bit
            }
        }
        int second = total ^ first;
        return new int[] {first, second};
    }
}
