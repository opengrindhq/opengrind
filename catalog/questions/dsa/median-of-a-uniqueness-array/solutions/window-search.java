class Solution {
    public int medianOfUniquenessArray(int[] nums) {
        int n = nums.length;
        int size = 1;
        for (int x : nums) size = Math.max(size, x + 1);
        boolean[] present = new boolean[size];
        int distinct = 0;
        for (int x : nums) {
            if (!present[x]) {
                present[x] = true;
                distinct++;
            }
        }
        long total = (long) n * (n + 1) / 2;
        // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
        long target = (total - 1) / 2 + 1;
        int low = 1, high = distinct;
        while (low < high) {
            int mid = (low + high) / 2;
            int[] seen = new int[size];
            int have = 0, left = 0;
            long count = 0;
            for (int right = 0; right < n; right++) {
                if (seen[nums[right]] == 0) have++;
                seen[nums[right]]++;
                while (have > mid) {
                    int y = nums[left];
                    seen[y]--;
                    if (seen[y] == 0) have--;
                    left++;
                }
                count += right - left + 1;
            }
            if (count >= target) high = mid;
            else low = mid + 1;
        }
        return low;
    }
}
