class Solution {
    public int beautifulSubsets(int[] nums, int k) {
        int n = nums.length;
        int count = 0;
        // Each mask is one subset: bit i says whether position i is in it.
        for (int mask = 1; mask < (1 << n); mask++) {
            List<Integer> picked = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) picked.add(nums[i]);
            }
            boolean clash = hasClash(picked, k);
            if (!clash) count++;
        }
        return count;
    }

    private boolean hasClash(List<Integer> picked, int k) {
        for (int i = 0; i < picked.size(); i++) {
            for (int j = i + 1; j < picked.size(); j++) {
                if (Math.abs(picked.get(i) - picked.get(j)) == k) return true;
            }
        }
        return false;
    }
}
