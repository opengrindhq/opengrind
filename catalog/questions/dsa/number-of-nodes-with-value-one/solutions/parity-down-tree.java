class Solution {
    public int countOnes(int n, int[] queries) {
        int[] flip = new int[n + 1];
        for (int q : queries) flip[q] ^= 1;
        int[] value = new int[n + 1];
        int total = 0;
        for (int v = 1; v <= n; v++) {
            value[v] = value[v / 2] ^ flip[v];
            total += value[v];
        }
        return total;
    }
}
