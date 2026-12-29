class Solution {
    public long[] sumExcludingSelf(long[] arr) {
        long total = 0;
        for (int i = 0; i < arr.length; i++) total += arr[i];
        long[] out = new long[arr.length];
        for (int i = 0; i < arr.length; i++) {
            long others = total - arr[i];
            out[i] = others;
        }
        return out;
    }
}
