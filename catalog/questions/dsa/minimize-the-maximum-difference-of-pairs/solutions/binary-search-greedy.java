class Solution {
    public int minimizeMax(int[] nums, int p) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int low = 0, high = values[values.length - 1] - values[0];
        while (low < high) {
            int middle = low + (high - low) / 2;
            int pairs = 0;
            int i = 0;
            while (i + 1 < values.length) {
                if (values[i + 1] - values[i] <= middle) {
                    pairs++;
                    i += 2;
                } else {
                    i++;
                }
            }
            if (pairs >= p) {
                high = middle;
            } else {
                low = middle + 1;
            }
        }
        return low;
    }
}
