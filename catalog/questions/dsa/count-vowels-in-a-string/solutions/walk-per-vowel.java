class Solution {
    public int countVowels(String s) {
        String vowels = "aeiouAEIOU";
        int count = 0;
        for (int v = 0; v < vowels.length(); v++) {
            char vowel = vowels.charAt(v);
            for (int i = 0; i < s.length(); i++) {
                char ch = s.charAt(i);
                if (ch == vowel) count++;
            }
        }
        return count;
    }
}
