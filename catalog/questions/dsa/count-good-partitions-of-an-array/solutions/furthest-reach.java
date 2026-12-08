class Solution {
    public int countGoodPartitions(int[] nums) {
        final long mod = 1000000007L;
        Map<Integer, Integer> last = new HashMap<>();
        for (int i = 0; i < nums.length; i++) last.put(nums[i], i);
        int reach = -1, spots = 0;
        for (int i = 0; i < nums.length; i++) {
            reach = Math.max(reach, last.get(nums[i]));
            if (reach == i) spots++;
        }
        long result = 1;
        for (int i = 1; i < spots; i++) result = result * 2 % mod;
        return (int) result;
    }
}
