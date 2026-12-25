class Solution {
    public int[] replaceElements(int[] arr) {
        int n = arr.length;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            int best = -1;
            for (int j = i + 1; j < n; j++) {
                if (arr[j] > best) {
                    best = arr[j];
                }
            }
            result[i] = best;
        }
        return result;
    }
}
