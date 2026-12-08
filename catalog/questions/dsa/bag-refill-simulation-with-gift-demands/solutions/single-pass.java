class Solution {
    public int[] bagRefill(int capacity, int threshold, int[] demands) {
        int current = capacity;
        int[] result = new int[demands.length];
        for (int i = 0; i < demands.length; i++) {
            int demand = demands[i];
            if (demand > current) {
                result[i] = -1;
                continue;
            }
            current -= demand;
            if (current < threshold) {
                current = capacity;
            }
            result[i] = current;
        }
        return result;
    }
}
