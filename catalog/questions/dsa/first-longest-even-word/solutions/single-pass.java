class Solution {
    public String firstLongestEvenWord(String text) {
        // When the text is all spaces, this gives one empty piece. Its length, 0, never beats bestLen.
        String[] words = text.trim().split(" +");
        int bestAt = -1;  // where the kept word is; -1 while there is none
        int bestLen = 0;
        for (int i = 0; i < words.length; i++) {
            int n = words[i].length();
            int spare = n % 2;  // 1 when one letter is left without a partner
            if (spare == 0 && n > bestLen) {
                bestAt = i;
                bestLen = n;
            }
        }
        return bestAt == -1 ? "00" : words[bestAt];
    }
}
