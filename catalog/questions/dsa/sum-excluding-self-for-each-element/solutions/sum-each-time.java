class Solution {
    public long[] sumExcludingSelf(long[] arr) {
        long[] out = new long[arr.length];
        for (int i = 0; i < arr.length; i++) {
            long others = 0;
            for (int j = 0; j < arr.length; j++) {
                if (j != i) others += arr[j];
            }
            out[i] = others;
        }
        return out;
    }
}
