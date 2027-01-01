class Solution {
    private int gcd(int a, int b) {
        while (b != 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }

    public int[] coolSequence(int n) {
        if (n <= 2) return new int[]{-1};
        // 1 shares nothing with any sum, so start from 2.
        int[] picks = new int[n];
        for (int i = 0; i < n; i++) picks[i] = i + 2;
        while (true) {
            int total = 0;
            int common = 0;
            for (int a : picks) {
                total += a;
                common = gcd(common, a);
            }
            boolean allShare = true;
            for (int a : picks)
                if (gcd(a, total) == 1) allShare = false;
            if (common == 1 && allShare) return picks;
            // Move on to the next set: raise the last number that can still grow.
            int i = n - 1;
            while (i >= 0 && picks[i] == 60000 - (n - 1 - i)) i--;
            if (i < 0) return new int[]{-1};
            picks[i]++;
            for (int j = i + 1; j < n; j++) picks[j] = picks[j - 1] + 1;
        }
    }
}
