class Solution {
    public int[] pairwiseXorTransform(int[] arr) {
        int n = arr.length;
        int[] out = new int[n];
        for (int i = 0; i < n - 1; i++) {
            int j = i + 1;
            int value = arr[i] ^ arr[j];
            out[i] = value;
        }
        out[n - 1] = arr[n - 1];
        return out;
    }
}
