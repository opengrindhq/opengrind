class Solution {
    public int[] secondLargestAndSmallest(int[] a) {
        int low1 = Integer.MAX_VALUE, low2 = Integer.MAX_VALUE, high1 = -1, high2 = -1;
        for (int x : a) {
            if (x < low1) { low2 = low1; low1 = x; }
            else if (x < low2) low2 = x;
            if (x > high1) { high2 = high1; high1 = x; }
            else if (x > high2) high2 = x;
        }
        return new int[]{high2, low2};
    }
}
