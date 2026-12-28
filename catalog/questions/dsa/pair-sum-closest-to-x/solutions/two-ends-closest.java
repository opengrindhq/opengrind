class Solution {
    public int[] closestPairSum(int[] arr, int x) {
        int left = 0, right = arr.length - 1;
        int[] best = null;
        int bestGap = Integer.MAX_VALUE;
        while (left < right) {
            int low = arr[left], high = arr[right];  // the smallest and largest values still in play
            int total = low + high;
            int gap = Math.abs(total - x);
            if (gap < bestGap) {
                bestGap = gap;
                best = new int[] {low, high};
            }
            if (total < x) {
                left++;  // low with any other partner sums no higher
            } else if (total > x) {
                right--;  // high with any other partner sums no lower
            } else {
                break;  // a gap of 0 can't be beaten
            }
        }
        return best;
    }
}
