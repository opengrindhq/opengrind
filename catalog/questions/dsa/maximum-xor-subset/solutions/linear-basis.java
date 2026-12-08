class Solution {
    public int maxXorSubset(int[] arr) {
        int[] basis = new int[31];
        for (int x : arr) {
            for (int bit = 30; bit >= 0; bit--) {
                if (((x >> bit) & 1) == 0) continue;
                if (basis[bit] == 0) {
                    basis[bit] = x;
                    break;
                }
                x ^= basis[bit];
            }
        }
        int best = 0;
        for (int bit = 30; bit >= 0; bit--) {
            if (basis[bit] != 0 && (best ^ basis[bit]) > best) best ^= basis[bit];
        }
        return best;
    }
}
