class Solution {
    public String reverseVowels(String s) {
        StringBuilder backwards = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (isVowel(c)) {
                backwards.append(c);
            }
        }
        backwards.reverse();
        StringBuilder out = new StringBuilder();
        int k = 0;
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (isVowel(c)) {
                out.append(backwards.charAt(k));
                k++;
            } else {
                out.append(c);
            }
        }
        return out.toString();
    }

    private boolean isVowel(char c) {
        return "aeiouAEIOU".indexOf(c) >= 0;
    }
}
