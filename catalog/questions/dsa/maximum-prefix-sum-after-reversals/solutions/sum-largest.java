class Solution {
    public int maxPrefixSum(int[] a, int k) {
        int[] b = a.clone();
        Arrays.sort(b);
        int total = 0;
        for (int i = b.length - 1; i >= b.length - k; i--) total += b[i];
        return total;
    }
}
