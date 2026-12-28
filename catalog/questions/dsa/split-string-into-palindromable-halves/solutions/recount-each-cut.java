class Solution {
    // The letters that appear an odd number of times in s[from..to-1].
    private String oddLetters(String s, int from, int to) {
        int[] counts = new int[26];
        for (int i = from; i < to; i++) counts[s.charAt(i) - 'a']++;
        StringBuilder odd = new StringBuilder();
        for (int letter = 0; letter < 26; letter++) {
            if (counts[letter] % 2 == 1) odd.append((char) ('a' + letter));
        }
        return odd.toString();
    }

    public boolean canSplit(String s) {
        for (int cut = 1; cut < s.length(); cut++) {
            String leftOdd = oddLetters(s, 0, cut);
            String rightOdd = oddLetters(s, cut, s.length());
            if (leftOdd.length() <= 2 && rightOdd.length() <= 2) return true;
        }
        return false;
    }
}
