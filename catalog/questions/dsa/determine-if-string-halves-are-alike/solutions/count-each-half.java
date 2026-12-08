class Solution {
    public boolean halvesAreAlike(String s) {
        String vowels = "aeiouAEIOU";
        int half = s.length() / 2, first = 0, second = 0;
        for (int i = 0; i < s.length(); i++) {
            if (vowels.indexOf(s.charAt(i)) >= 0) {
                if (i < half) first++;
                else second++;
            }
        }
        return first == second;
    }
}
