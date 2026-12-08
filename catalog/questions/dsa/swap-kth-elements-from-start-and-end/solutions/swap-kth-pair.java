class Solution {
    public int[] swapKthFromEnds(int[] arr, int k) {
        int n = arr.length;
        int start = k - 1, end = n - k;
        int tmp = arr[start];
        arr[start] = arr[end];
        arr[end] = tmp;
        return arr;
    }
}
