class Solution {
    public int findTheDistanceValue(int[] arr1, int[] arr2, int d) {
        int count = 0;
        for (int x : arr1) {
            boolean clear = true;
            for (int y : arr2) {
                int gap = Math.abs(x - y);
                // One entry within d settles this value, so the rest need no measuring.
                if (gap <= d) {
                    clear = false;
                    break;
                }
            }
            if (clear) count++;
        }
        return count;
    }
}
