class Solution {
    public int countGp(int[] nums, int ratio) {
        final long MOD = 1000000007L;
        long total = 0;
        for (int j = 0; j < nums.length; j++) {
            List<Integer> firsts = new ArrayList<>();
            for (int i = 0; i < j; i++) {
                if ((long) nums[i] * ratio == nums[j]) firsts.add(i);
            }
            List<Integer> lasts = new ArrayList<>();
            for (int k = j + 1; k < nums.length; k++) {
                if (nums[k] == (long) nums[j] * ratio) lasts.add(k);
            }
            long before = firsts.size();
            long after = lasts.size();
            long made = before * after;
            total = (total + made) % MOD;
        }
        return (int) total;
    }
}
