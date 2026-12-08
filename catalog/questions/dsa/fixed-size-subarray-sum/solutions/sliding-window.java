class Solution {
    public boolean hasWindowWithSum(int[] arr, int k, int target) {
        long window = 0;
        for (int i = 0; i < k; i++) window += arr[i];
        if (window == target) return true;
        for (int end = k; end < arr.length; end++) {
            window += arr[end] - arr[end - k];
            if (window == target) return true;
        }
        return false;
    }
}
