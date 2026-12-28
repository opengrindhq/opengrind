class Solution {
    public int[] decode(int[] encoded) {
        int n = encoded.length + 1;
        int total = 0;
        for (int v = 1; v <= n; v++) total ^= v;
        int odd = 0;
        for (int i = 1; i < n - 1; i += 2) odd ^= encoded[i];
        int first = total ^ odd;
        int[] perm = new int[n];
        perm[0] = first;
        for (int i = 0; i < n - 1; i++) {
            int x = encoded[i];
            int previous = perm[i];
            int value = previous ^ x;
            perm[i + 1] = value;
        }
        return perm;
    }
}
