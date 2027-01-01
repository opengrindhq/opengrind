class Solution {
    public int[] bagRefill(int capacity, int threshold, int[] demands) {
        int[] result = new int[demands.length];
        for (int i = 0; i < demands.length; i++) {
            int current = capacity;
            int output = 0;
            for (int j = 0; j <= i; j++) {
                int demand = demands[j];
                if (demand > current) {
                    output = -1;
                    continue;
                }
                int left = current - demand;
                current = left;
                if (left < threshold) {
                    current = capacity;
                }
                output = current;
            }
            result[i] = output;
        }
        return result;
    }
}
