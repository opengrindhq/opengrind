class Solution {
    public int firstZeroIndex(int[] values) {
        int i = 0;
        while (i < values.length) {
            if (values[i] == 0) {
                return i;
            }
            // No zero can be closer than half the value, since each step changes the value by 2.
            i += Math.abs(values[i]) / 2;
        }
        return -1;
    }
}
