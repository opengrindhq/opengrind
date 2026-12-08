class Solution {
    public long[] sumExcludingSelf(long[] arr) {
        long total = 0;
        for (long x : arr) total += x;
        long[] out = new long[arr.length];
        for (int i = 0; i < arr.length; i++) out[i] = total - arr[i];
        return out;
    }
}
