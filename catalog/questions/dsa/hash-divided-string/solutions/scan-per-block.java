class Solution {
    public String stringHash(String s, int k) {
        StringBuilder result = new StringBuilder();
        for (int block = 0; block < s.length() / k; block++) {
            int total = 0;
            for (int i = 0; i < s.length(); i++) {
                if (i / k == block) {
                    int value = s.charAt(i) - 'a';
                    total += value;
                }
            }
            int rest = total % 26;
            char letter = (char) ('a' + rest);
            result.append(letter);
        }
        return result.toString();
    }
}
