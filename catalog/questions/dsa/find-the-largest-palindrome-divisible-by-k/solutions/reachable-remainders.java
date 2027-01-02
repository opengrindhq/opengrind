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
            int mirror = n - 1 - i;
            int weight = (power[mirror] + power[i]) % k;
            weights[i] = weight;
        }
        if (n % 2 == 1) {
            weights[half] = power[half]; // the middle digit stands alone, so it counts once
        }

        // reach[j] has bit r set when the slots from j onward can add up to remainder r (mod k).
        int[] reach = new int[slots + 1];
        reach[slots] = 1;
        for (int row = slots - 1; row >= 0; row--) {
            int mask = 0;
            for (int d = 0; d < 10; d++) {
                int add = d * weights[row] % k;
                mask |= shift(reach[row + 1], add, k, full);
            }
            reach[row] = mask;
        }

        int[] digits = new int[slots];
        int total = 0;
        for (int j = 0; j < slots; j++) {
            int low = j == 0 ? 1 : 0;
            for (int d = 9; d >= low; d--) {
                int rest = (total + d * weights[j]) % k;
                int need = (k - rest) % k; // what the later slots must add
                if (((reach[j + 1] >> need) & 1) == 1) {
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
