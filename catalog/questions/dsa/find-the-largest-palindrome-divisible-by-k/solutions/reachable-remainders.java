class Solution {
    private static int shift(int mask, int s, int k, int full) {
        return ((mask << s) | (mask >> (k - s))) & full;
    }

    public String largestPalindrome(int n, int k) {
        int full = (1 << k) - 1;
        int[] power = new int[n];
        power[0] = 1 % k;
        for (int p = 1; p < n; p++) {
            power[p] = power[p - 1] * 10 % k;
        }
        int half = n / 2;
        int slots = half + (n % 2);
        int[] weights = new int[slots];
        for (int i = 0; i < half; i++) {
            weights[i] = (power[n - 1 - i] + power[i]) % k;
        }
        if (n % 2 == 1) {
            weights[half] = power[half];
        }

        int[] reach = new int[slots + 1];
        reach[slots] = 1;
        for (int j = slots - 1; j >= 0; j--) {
            int mask = 0;
            for (int d = 0; d < 10; d++) {
                mask |= shift(reach[j + 1], d * weights[j] % k, k, full);
            }
            reach[j] = mask;
        }

        int[] digits = new int[slots];
        int total = 0;
        for (int j = 0; j < slots; j++) {
            int low = j == 0 ? 1 : 0;
            for (int d = 9; d >= low; d--) {
                int rest = (total + d * weights[j]) % k;
                if (((reach[j + 1] >> ((k - rest) % k)) & 1) == 1) {
                    digits[j] = d;
                    total = rest;
                    break;
                }
            }
        }

        StringBuilder head = new StringBuilder();
        for (int i = 0; i < half; i++) {
            head.append(digits[i]);
        }
        StringBuilder out = new StringBuilder(head);
        if (n % 2 == 1) {
            out.append(digits[half]);
        }
        out.append(head.reverse());
        return out.toString();
    }
}
