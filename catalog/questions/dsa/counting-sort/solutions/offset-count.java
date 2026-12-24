class Solution {
    public int[] countingSort(int[] arr) {
        int lo = Integer.MAX_VALUE, hi = Integer.MIN_VALUE;
        for (int x : arr) { lo = Math.min(lo, x); hi = Math.max(hi, x); }
        int[] counts = new int[hi - lo + 1];  // one counter for every value from lo to hi
        for (int x : arr) {
            int slot = x - lo;  // the smallest value lands in slot 0
            counts[slot]++;
        }
        int[] out = new int[arr.length];
        int next = 0;
        for (int i = 0; i < counts.length; i++) {
            int copies = counts[i];
            int value = i + lo;  // the shift undone
            for (int c = 0; c < copies; c++) out[next++] = value;
        }
        return out;
    }
}
