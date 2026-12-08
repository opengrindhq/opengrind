class Solution {
    public int[] rearrangeAlternate(int[] arr) {
        int low = 0, high = arr.length - 1;
        int[] out = new int[arr.length];
        int k = 0;
        boolean takeHigh = true;
        while (low <= high) {
            out[k++] = takeHigh ? arr[high--] : arr[low++];
            takeHigh = !takeHigh;
        }
        return out;
    }
}
