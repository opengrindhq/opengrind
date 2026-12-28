class Solution {
    public long countSubstrings(String s) {
        // How many earlier prefixes left each remainder by 3, by 9 and by 7. The empty prefix leaves 0.
        int[] seen3 = {1, 0, 0};
        int[] seen9 = {1, 0, 0, 0, 0, 0, 0, 0, 0};
        int[] seen7 = {1, 0, 0, 0, 0, 0, 0};
        int sum9 = 0; // digit sum so far, modulo 9
        int weighted7 = 0; // sum of digit * weight so far, modulo 7
        int power5 = 1; // the next digit's weight: 1, 5, 25, ... modulo 7, since 5 undoes a 10 there
        long total = 0;
        for (int i = 0; i < s.length(); i++) {
            int d = s.charAt(i) - '0';
            sum9 = (sum9 + d) % 9;
            int sum3 = sum9 % 3;
            int part = d * power5;
            weighted7 = (weighted7 + part) % 7;
            power5 = power5 * 5 % 7;
            int starts = 0; // how many substrings that end here count
            if (d == 1 || d == 2 || d == 5) {
                starts = i + 1;
            } else if (d == 3 || d == 6) {
                starts = seen3[sum3];
            } else if (d == 9) {
                starts = seen9[sum9];
            } else if (d == 7) {
                starts = seen7[weighted7];
            } else if (d == 4) {
                starts = 1;
                if (i >= 1) {
                    int last2 = 10 * (s.charAt(i - 1) - '0') + d;
                    if (last2 % 4 == 0) starts += i;
                }
            } else if (d == 8) {
                starts = 1;
                if (i >= 1) {
                    int last2 = 10 * (s.charAt(i - 1) - '0') + d;
                    if (last2 % 8 == 0) starts += 1;
                    if (i >= 2) {
                        int last3 = 100 * (s.charAt(i - 2) - '0') + last2;
                        if (last3 % 8 == 0) starts += i - 1;
                    }
                }
            }
            total += starts;
            seen3[sum3]++;
            seen9[sum9]++;
            seen7[weighted7]++;
        }
        return total;
    }
}
