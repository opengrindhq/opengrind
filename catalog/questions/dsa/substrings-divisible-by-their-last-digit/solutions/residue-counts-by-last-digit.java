class Solution {
    public long countSubstrings(String s) {
        long total = 0;
        long[] seen3 = new long[3];
        long[] seen9 = new long[9];
        long[] seen7 = new long[7];
        seen3[0] = 1;
        seen9[0] = 1;
        seen7[0] = 1;
        int sum9 = 0, weighted7 = 0, power5 = 1;
        for (int i = 0; i < s.length(); i++) {
            int d = s.charAt(i) - '0';
            sum9 = (sum9 + d) % 9;
            weighted7 = (weighted7 + d * power5) % 7;
            power5 = power5 * 5 % 7;
            if (d != 0) {
                if (d == 1 || d == 2 || d == 5) {
                    total += i + 1;
                } else if (d == 3 || d == 6) {
                    total += seen3[sum9 % 3];
                } else if (d == 9) {
                    total += seen9[sum9];
                } else if (d == 7) {
                    total += seen7[weighted7];
                } else if (d == 4) {
                    total += 1;
                    if (i >= 1 && (10 * (s.charAt(i - 1) - '0') + d) % 4 == 0) total += i;
                } else {
                    total += 1;
                    if (i >= 1 && (10 * (s.charAt(i - 1) - '0') + d) % 8 == 0) total += 1;
                    if (i >= 2 && (100 * (s.charAt(i - 2) - '0') + 10 * (s.charAt(i - 1) - '0') + d) % 8 == 0) total += i - 1;
                }
            }
            seen3[sum9 % 3]++;
            seen9[sum9]++;
            seen7[weighted7]++;
        }
        return total;
    }
}
