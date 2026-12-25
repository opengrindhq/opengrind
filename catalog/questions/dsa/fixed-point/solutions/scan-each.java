class Solution {
    public int fixedPoint(int[] arr) {
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            if (value == i) {
                return i;
            }
        }
        return -1;
    }
}
