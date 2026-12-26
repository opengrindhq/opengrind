class Solution {
    public int[] sortEvenOdd(int[] nums) {
        int[] result = nums.clone();
        int n = result.length;
        for (int start = 0; start < 2; start++) {
            boolean descending = start == 1;
            int size = (n + 1 - start) / 2;
            int[] group = new int[size];
            for (int k = 0; k < size; k++) {
                group[k] = result[start + 2 * k];
            }
            // Bubble sort the group: swap neighbours that are out of order.
            for (int end = size - 1; end > 0; end--) {
                for (int k = 0; k < end; k++) {
                    int left = group[k], right = group[k + 1];
                    boolean outOfOrder = descending ? left < right : left > right;
                    if (outOfOrder) {
                        group[k] = right;
                        group[k + 1] = left;
                    }
                }
            }
            for (int k = 0; k < size; k++) {
                result[start + 2 * k] = group[k];
            }
        }
        return result;
    }
}
