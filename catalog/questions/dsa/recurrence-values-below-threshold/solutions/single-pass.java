class Solution {
    public int[] recurrenceValuesBelowThreshold(int[] a, int b, int k, int m) {
        int[] out = new int[a.length];
        int count = 0;
        long s = 0;
        for (int x : a) {
            s = (x * s + b) % m;
            if (s <= k) {
                out[count++] = (int) s;
            }
        }
        return Arrays.copyOf(out, count);
    }
}
