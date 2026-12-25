class Solution {
    public int[] replaceElements(int[] arr) {
        int[] result = new int[arr.length];
        int best = -1;
        for (int i = arr.length - 1; i >= 0; i--) {
            result[i] = best;
            int value = arr[i];
            best = Math.max(best, value);
        }
        return result;
    }
}
