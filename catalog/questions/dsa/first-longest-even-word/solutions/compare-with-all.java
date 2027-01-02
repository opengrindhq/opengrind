class Solution {
    public String firstLongestEvenWord(String text) {
        String[] words = text.trim().split(" +");
        for (int i = 0; i < words.length; i++) {
            int n = words[i].length();
            int spare = n % 2;  // 1 when one letter is left without a partner
            // When the text is all spaces, the split gives one empty piece, which is no word.
            if (n == 0 || spare == 1) continue;
            int beatenBy = -1;  // where a longer even word is; -1 while none is found
            for (int j = 0; j < words.length; j++) {
                int m = words[j].length();
                if (m % 2 == 0 && m > n) {
                    beatenBy = j;
                    break;
                }
            }
            if (beatenBy == -1) return words[i];
        }
        return "00";
    }
}
