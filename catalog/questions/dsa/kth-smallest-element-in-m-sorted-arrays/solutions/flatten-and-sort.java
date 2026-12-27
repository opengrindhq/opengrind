class Solution {
    public int kthSmallest(int[][] arrays, int k) {
        int total = 0;
        for (int[] arr : arrays) total += arr.length;
        int[] gathered = new int[total];
        int filled = 0;
        for (int[] arr : arrays) {
            for (int v : arr) gathered[filled++] = v;
        }
        int[] values = gathered.clone();
        Arrays.sort(values);
        // k counts from 1, and positions count from 0.
        int position = k - 1;
        return values[position];
    }
}
