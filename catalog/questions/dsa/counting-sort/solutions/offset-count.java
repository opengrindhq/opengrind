class Solution {
    public int[] countingSort(int[] arr) {
        int lo = Integer.MAX_VALUE, hi = Integer.MIN_VALUE;
        for (int x : arr) { lo = Math.min(lo, x); hi = Math.max(hi, x); }
        int[] counts = new int[hi - lo + 1];
        for (int x : arr) counts[x - lo]++;
        int[] out = new int[arr.length];
        int k = 0;
        for (int i = 0; i < counts.length; i++)
            for (int c = 0; c < counts[i]; c++) out[k++] = i + lo;
        return out;
    }
}
