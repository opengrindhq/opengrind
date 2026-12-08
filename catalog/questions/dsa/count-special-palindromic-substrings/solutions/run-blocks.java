class Solution {
    public int countSpecialPalindromes(String s) {
        char[] chars = new char[s.length()];
        int[] lens = new int[s.length()];
        int m = 0;
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (m > 0 && chars[m - 1] == c) {
                lens[m - 1]++;
            } else {
                chars[m] = c;
                lens[m] = 1;
                m++;
            }
        }
        int total = 0;
        for (int k = 0; k < m; k++) total += lens[k] * (lens[k] - 1) / 2;
        for (int j = 1; j + 1 < m; j++) {
            if (lens[j] == 1 && chars[j - 1] == chars[j + 1]) {
                total += Math.min(lens[j - 1], lens[j + 1]);
            }
        }
        return total;
    }
}
