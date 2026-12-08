class Solution {
    public int sumMaxMin(int[] arr) {
        int lo = arr[0], hi = arr[0];
        for (int i = 1; i < arr.length; i++) {
            if (arr[i] < lo) lo = arr[i];
            else if (arr[i] > hi) hi = arr[i];
        }
        return lo + hi;
    }
}
