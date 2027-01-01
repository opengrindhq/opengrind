class Solution {
    public int minimumAddedInteger(int[] nums1, int[] nums2) {
        int[] a = nums1.clone();
        int[] b = nums2.clone();
        Arrays.sort(a);
        Arrays.sort(b);
        int best = Integer.MAX_VALUE;
        // Two deletions leave the smallest survivor at one of the first three sorted positions.
        for (int i = 0; i < 3; i++) {
            int x = b[0] - a[i];
            if (x >= best) continue;
            // Both lists are in order, so one pass matches what it can and skips the deleted values.
            int j = 0;
            for (int k = 0; k < a.length; k++) {
                int moved = a[k] + x;
                if (j < b.length && moved == b[j]) j++;
            }
            if (j == b.length) best = x;
        }
        return best;
    }
}
