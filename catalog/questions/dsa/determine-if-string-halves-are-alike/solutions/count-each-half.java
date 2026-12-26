class Solution {
    public boolean halvesAreAlike(String s) {
        String vowels = "aeiouAEIOU";
        int half = s.length() / 2, first = 0, second = 0;
        for (int i = 0; i < s.length(); i++) {
            boolean isVowel = vowels.indexOf(s.charAt(i)) >= 0;
            if (isVowel) {
                if (i < half) first++;
                else second++;
            }
        }
        return first == second;
    }
}
