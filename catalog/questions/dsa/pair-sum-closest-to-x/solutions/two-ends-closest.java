class Solution {
    public int[] closestPairSum(int[] arr, int x) {
        int left = 0, right = arr.length - 1;
        int[] best = null;
        int bestGap = Integer.MAX_VALUE;
        while (left < right) {
            int total = arr[left] + arr[right];
            int gap = Math.abs(total - x);
            if (gap < bestGap) {
                bestGap = gap;
                best = new int[] {arr[left], arr[right]};
            }
            if (total < x) {
                left++;
            } else if (total > x) {
                right--;
            } else {
                break;
            }
        }
        return best;
    }
}
