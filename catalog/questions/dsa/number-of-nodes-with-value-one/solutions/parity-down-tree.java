class Solution {
    public int countOnes(int n, int[] queries) {
        int[] flip = new int[n + 1];
        for (int q : queries) flip[q] ^= 1;
        int[] value = new int[n + 1];
        int total = 0;
        for (int v = 1; v <= n; v++) {
            int parent = v / 2;
            value[v] = value[parent] ^ flip[v];
            total += value[v];
        }
        return total;
    }
}
