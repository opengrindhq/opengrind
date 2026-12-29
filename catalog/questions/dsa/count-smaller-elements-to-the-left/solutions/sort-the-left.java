import java.util.Arrays;

class Solution {
    public int countSmallerLeft(int[] arr, int k) {
        int target = arr[k];
        int[] left = Arrays.copyOfRange(arr, 0, k);
        Arrays.sort(left);
        int count = 0;
        for (int value : left) {
            if (value >= target) {
                break;
            }
            count++;
        }
        return count;
    }
}
