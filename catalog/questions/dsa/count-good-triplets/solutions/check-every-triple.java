class Solution {
    public int countGoodTriplets(int[] arr, int a, int b, int c) {
        int n = arr.length;
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int gapIj = Math.abs(arr[i] - arr[j]);
                if (gapIj > a) continue; // every triple starting with this pair fails
                for (int k = j + 1; k < n; k++) {
                    int gapJk = Math.abs(arr[j] - arr[k]);
                    int gapIk = Math.abs(arr[i] - arr[k]);
                    boolean good = gapJk <= b && gapIk <= c;
                    if (good) count++;
                }
            }
        }
        return count;
    }
}
