class Solution {
    public int maxRepOpt1(String text) {
        int[] total = new int[26];
        for (int i = 0; i < text.length(); i++) total[text.charAt(i) - 'a']++;
        int best = 0;
        for (int letter = 0; letter < 26; letter++) {
            if (total[letter] == 0) continue;
            int left = 0, others = 0;
            for (int right = 0; right < text.length(); right++) {
                if (text.charAt(right) - 'a' != letter) others++;
                while (others > 1) {
                    if (text.charAt(left) - 'a' != letter) others--;
                    left++;
                }
                best = Math.max(best, Math.min(right - left + 1, total[letter]));
            }
        }
        return best;
    }
}
