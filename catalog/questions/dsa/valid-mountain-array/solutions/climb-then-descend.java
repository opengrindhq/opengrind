class Solution {
    public boolean validMountainArray(int[] arr) {
        int n = arr.length;
        int peak = 0;
        while (peak + 1 < n && arr[peak] < arr[peak + 1]) peak++;
        if (peak == 0 || peak == n - 1) return false;
        int end = peak;
        while (end + 1 < n && arr[end] > arr[end + 1]) end++;
        boolean reached = end == n - 1;
        return reached;
    }
}
