class Solution {
    public int countGoodPartitions(int[] nums) {
        final long mod = 1000000007L;
        Map<Integer, Integer> last = new HashMap<>();
        for (int i = 0; i < nums.length; i++) last.put(nums[i], i);
        int reach = -1, spots = 0;
        for (int i = 0; i < nums.length; i++) {
            int end = last.get(nums[i]);
            reach = Math.max(reach, end);
            if (reach == i) spots++;
        }
        int gaps = spots - 1;  // the last spot is the end of the array, not a gap
        long result = 1;
        for (int i = 0; i < gaps; i++) result = result * 2 % mod;
        return (int) result;
    }
}
