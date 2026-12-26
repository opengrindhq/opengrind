class Solution {
    public int[] sumZero(int n) {
        // The array starts as all zeros, so for an odd n the last place already holds the zero it needs.
        int[] values = new int[n];
        int index = 0;
        for (int k = 1; k <= n / 2; k++) {
            values[index++] = k;
            values[index++] = -k;
        }
        return values;
    }
}
