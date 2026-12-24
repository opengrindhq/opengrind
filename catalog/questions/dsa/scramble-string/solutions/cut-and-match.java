class Solution {
    public boolean isScramble(String s1, String s2) {
        int n = s1.length();
        // memo[a][b][length]: can the piece of s1 starting at a become the piece of s2 starting at b?
        // 0 is not worked out yet, 1 is yes, 2 is no.
        byte[][][] memo = new byte[n][n][n + 1];
        return same(s1, s2, 0, 0, n, memo);
    }

    private boolean same(String s1, String s2, int a, int b, int length, byte[][][] memo) {
        if (memo[a][b][length] != 0) {
            return memo[a][b][length] == 1;
        }
        String piece1 = s1.substring(a, a + length);
        String piece2 = s2.substring(b, b + length);
        boolean match = piece1.equals(piece2);
        // Pieces with different letters can never match, so only cut when the letters agree.
        if (!match && sortedLetters(piece1).equals(sortedLetters(piece2))) {
            boolean fits = false;
            for (int cut = 1; cut < length; cut++) {
                int rest = length - cut;
                // Kept in order: s1's first part must sit at the front of s2's piece.
                int first = b;
                int second = b + cut;
                boolean firstFits = same(s1, s2, a, first, cut, memo);
                boolean secondFits = firstFits && same(s1, s2, a + cut, second, rest, memo);
                fits = firstFits && secondFits;
                if (!fits) {
                    // Swapped: it must sit at the end, behind the other part.
                    first = b + rest;
                    second = b;
                    firstFits = same(s1, s2, a, first, cut, memo);
                    secondFits = firstFits && same(s1, s2, a + cut, second, rest, memo);
                    fits = firstFits && secondFits;
                }
                if (fits) {
                    break;
                }
            }
            match = fits;
        }
        memo[a][b][length] = (byte) (match ? 1 : 2);
        return match;
    }

    private String sortedLetters(String piece) {
        char[] letters = piece.toCharArray();
        Arrays.sort(letters);
        return new String(letters);
    }
}
