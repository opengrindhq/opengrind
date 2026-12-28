class Solution {
    public int[] findSubarray(int[] arr) {
        int n = arr.length;
        for (int l = 0; l < n; l++) {
            int mx = arr[l], mn = arr[l];
            for (int r = l; r < n; r++) {
                mx = Math.max(mx, arr[r]);
                mn = Math.min(mn, arr[r]);
                int gap = mx - mn;
                int length = r - l + 1;
                if (gap > length) return new int[]{l + 1, r + 1};
            }
        }
        return new int[]{-1, -1};
    }
}
