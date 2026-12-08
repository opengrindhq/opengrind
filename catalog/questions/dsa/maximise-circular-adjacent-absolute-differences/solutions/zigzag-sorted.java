class Solution {
    public int maxCircularSum(int[] arr) {
        int[] values = arr.clone();
        Arrays.sort(values);
        int n = values.length;
        int[] order = new int[n];
        int lo = 0, hi = n - 1;
        for (int i = 0; i < n; i++) {
            order[i] = (i % 2 == 0) ? values[lo++] : values[hi--];
        }
        int total = 0;
        for (int i = 0; i < n; i++) {
            total += Math.abs(order[i] - order[(i + 1) % n]);
        }
        return total;
    }
}
