class Solution {
    // The letter that settles each digit, from zero to nine.
    private static final String LETTER = "zowhufxsgi";
    // The other digits whose words use that same letter.
    private static final int[][] OTHERS = {{}, {0, 2, 4}, {}, {8}, {}, {4}, {}, {6}, {}, {5, 6, 8}};
    // Every digit comes after its OTHERS, so their counts are known when it needs them.
    private static final int[] ORDER = {0, 2, 4, 6, 8, 1, 3, 5, 7, 9};

    public String originalDigits(String s) {
        int[] letters = new int[26];
        for (char ch : s.toCharArray()) letters[ch - 'a']++;
        int[] count = new int[10];
        for (int digit : ORDER) {
            char letter = LETTER.charAt(digit);
            int[] others = OTHERS[digit];
            int total = letters[letter - 'a'];
            int taken = 0;  // how many of this letter the other words use
            for (int other : others) taken += count[other];
            count[digit] = total - taken;
        }
        StringBuilder out = new StringBuilder();
        for (int digit = 0; digit < 10; digit++) {
            for (int i = 0; i < count[digit]; i++) out.append((char) ('0' + digit));
        }
        return out.toString();
    }
}
