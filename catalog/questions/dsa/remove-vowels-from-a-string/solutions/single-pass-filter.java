class Solution {
    public String removeVowels(String text) {
        String vowels = "aeiouAEIOU";
        StringBuilder out = new StringBuilder();
        for (char ch : text.toCharArray()) {
            if (vowels.indexOf(ch) < 0) {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
