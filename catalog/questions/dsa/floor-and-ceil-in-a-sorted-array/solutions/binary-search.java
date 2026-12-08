class Solution {
    public int[] floorAndCeil(int[] nums, int x) {
        int n = nums.length;
        int lo = 0, hi = n;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (nums[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        int ceil = lo < n ? nums[lo] : -1;
        int floor;
        if (lo < n && nums[lo] == x) floor = x;
        else if (lo > 0) floor = nums[lo - 1];
        else floor = -1;
        return new int[]{floor, ceil};
    }
}
