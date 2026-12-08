class Solution {
    public int[] findPattern(int[][] matrix, String[] pattern) {
        int rows = matrix.length, cols = matrix[0].length;
        int pr = pattern.length, pc = pattern[0].length();
        for (int top = 0; top + pr <= rows; top++) {
            for (int left = 0; left + pc <= cols; left++) {
                int[] letterToDigit = new int[26];
                int[] digitToLetter = new int[10];
                Arrays.fill(letterToDigit, -1);
                Arrays.fill(digitToLetter, -1);
                boolean ok = true;
                for (int i = 0; i < pr && ok; i++) {
                    for (int j = 0; j < pc && ok; j++) {
                        char ch = pattern[i].charAt(j);
                        int d = matrix[top + i][left + j];
                        if (Character.isDigit(ch)) {
                            ok = (ch - '0' == d);
                        } else if (letterToDigit[ch - 'a'] != -1) {
                            ok = (letterToDigit[ch - 'a'] == d);
                        } else if (digitToLetter[d] != -1) {
                            ok = false;
                        } else {
                            letterToDigit[ch - 'a'] = d;
                            digitToLetter[d] = ch - 'a';
                        }
                    }
                }
                if (ok) return new int[]{top, left};
            }
        }
        return new int[]{-1, -1};
    }
}
