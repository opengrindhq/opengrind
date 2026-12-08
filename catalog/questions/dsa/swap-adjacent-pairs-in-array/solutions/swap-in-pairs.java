class Solution {
    public int[] swapAdjacentPairs(int[] arr) {
        for (int i = 0; i + 1 < arr.length; i += 2) {
            int t = arr[i];
            arr[i] = arr[i + 1];
            arr[i + 1] = t;
        }
        return arr;
    }
}
