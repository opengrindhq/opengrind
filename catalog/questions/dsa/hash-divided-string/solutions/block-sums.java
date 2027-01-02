class Solution {
    public String stringHash(String s, int k) {
        StringBuilder result = new StringBuilder();
        for (int start = 0; start < s.length(); start += k) {
            int total = 0;
            for (int i = start; i < start + k; i++) {
                int value = s.charAt(i) - 'a';
                total += value;
            }
            int rest = total % 26;
            char letter = (char) ('a' + rest);
            result.append(letter);
        }
        return result.toString();
    }
}
