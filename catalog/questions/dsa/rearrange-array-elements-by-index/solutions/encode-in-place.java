class Solution {
    public void rearrangeByIndex(int[] arr) {
        int n = arr.length;
        for (int i = 0; i < n; i++) {
            arr[i] += (arr[arr[i]] % n) * n;
        }
        for (int i = 0; i < n; i++) {
            arr[i] /= n;
        }
    }
}
