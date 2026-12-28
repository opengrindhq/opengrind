class Solution {
    public int maxRepOpt1(String text) {
        int[] total = new int[26];
        for (int i = 0; i < text.length(); i++) total[text.charAt(i) - 'a']++;
        int best = 0;
        for (int letter = 0; letter < 26; letter++) {
            int copies = total[letter]; // how many of this letter the whole text has
            if (copies == 0) continue;
            int left = 0, others = 0; // others: letters in the window that aren't `letter`
            for (int right = 0; right < text.length(); right++) {
                if (text.charAt(right) - 'a' != letter) others++;
                while (others > 1) {
                    if (text.charAt(left) - 'a' != letter) others--;
                    left++;
                }
                int size = right - left + 1;
                int length = Math.min(size, copies); // a swap can't add copies the text doesn't have
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
