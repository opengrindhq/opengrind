class Solution {
    public int minimumAddedInteger(int[] nums1, int[] nums2) {
        int[] a = nums1.clone();
        int[] b = nums2.clone();
        Arrays.sort(a);
        Arrays.sort(b);
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < 3; i++) {
            int x = b[0] - a[i];
            if (x >= best) continue;
            int j = 0;
            for (int v : a) {
                if (j < b.length && v + x == b[j]) j++;
            }
            if (j == b.length) best = x;
        }
        return best;
    }
}
