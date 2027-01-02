class Solution {
    public int[] swapAdjacentPairs(int[] arr) {
        int stop = arr.length - 1;
        for (int i = 0; i < stop; i += 2) {
            int t = arr[i];
            arr[i] = arr[i + 1];
            arr[i + 1] = t;
        }
        return arr;
    }
}
