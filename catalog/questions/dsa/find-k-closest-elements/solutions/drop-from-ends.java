import java.util.Arrays;

class Solution {
    public int[] findClosestElements(int[] arr, int k, int x) {
        int left = 0, right = arr.length - 1;
        while (right - left + 1 > k) {
            int first = arr[left], last = arr[right];
            int firstGap = Math.abs(first - x);
            int lastGap = Math.abs(last - x);
            // The farther end value goes. On a tie the larger one, at the right end, goes.
            if (firstGap > lastGap) {
                left++;
            } else {
                right--;
            }
        }
        return Arrays.copyOfRange(arr, left, right + 1);
    }
}
