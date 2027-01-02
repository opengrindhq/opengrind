class Solution {
    public long makeSubKSumEqual(int[] arr, int k) {
        int n = arr.length;
        // Equal window sums force arr[i] == arr[(i + k) % n], so each class of indices mod gcd(n, k) holds one value.
        int a = n, b = k;
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        int groups = a;
        int size = n / groups;
        long total = 0;
        for (int start = 0; start < groups; start++) {
            int[] values = new int[size];
            for (int i = 0; i < size; i++) {
                values[i] = arr[start + i * groups];
            }
            Arrays.sort(values);
            int middle = values[size / 2];
            long cost = 0;
            for (int v : values) {
                long gap = Math.abs((long) v - middle);
                cost += gap;
            }
            total += cost;
        }
        return total;
    }
}
