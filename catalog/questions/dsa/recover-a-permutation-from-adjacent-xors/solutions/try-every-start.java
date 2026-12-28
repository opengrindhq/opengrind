import java.util.Arrays;

class Solution {
    public int[] decode(int[] encoded) {
        int n = encoded.length + 1;
        for (int first = 1; first <= n; first++) {
            int[] perm = new int[n];
            perm[0] = first;
            for (int i = 0; i < n - 1; i++) perm[i + 1] = perm[i] ^ encoded[i];
            int[] ordered = perm.clone();
            Arrays.sort(ordered);
            boolean fits = true;
            for (int i = 0; i < n; i++) {
                if (ordered[i] != i + 1) fits = false;
            }
            if (fits) return perm;
        }
        return new int[0];
    }
}
