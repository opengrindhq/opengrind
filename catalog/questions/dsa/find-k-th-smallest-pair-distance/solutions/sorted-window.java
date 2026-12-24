class Solution {
    public int smallestDistancePair(int[] nums, int k) {
        int[] a = nums.clone();
        Arrays.sort(a);
        int lo = 0, hi = a[a.length - 1] - a[0];
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            long pairs = 0;
            int left = 0;
            for (int right = 0; right < a.length; right++) {
                while (a[right] - a[left] > mid) left++;
                int partners = right - left;
                pairs += partners;
            }
            if (pairs >= k) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
}
