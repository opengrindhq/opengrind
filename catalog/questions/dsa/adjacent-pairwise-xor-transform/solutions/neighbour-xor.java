class Solution {
    public int[] pairwiseXorTransform(int[] arr) {
        int n = arr.length;
        int[] out = new int[n];
        for (int i = 0; i < n - 1; i++) {
            out[i] = arr[i] ^ arr[i + 1];
        }
        out[n - 1] = arr[n - 1];
        return out;
    }
}
