class Solution {
    public String maximumDifferenceParity(int[] arr) {
        int lo = arr[0], hi = arr[0];
        for (int v : arr) {
            lo = Math.min(lo, v);
            hi = Math.max(hi, v);
        }
        return (hi - lo) % 2 == 1 ? "ODD" : "EVEN";
    }
}
