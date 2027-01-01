class Solution {
    public int countVowels(String s) {
        String vowels = "aeiouAEIOU";
        int count = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (vowels.indexOf(ch) >= 0) count++;
        }
        return count;
    }
}
