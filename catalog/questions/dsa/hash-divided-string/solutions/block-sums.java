class Solution {
    public String stringHash(String s, int k) {
        StringBuilder result = new StringBuilder();
        for (int start = 0; start < s.length(); start += k) {
            int total = 0;
            for (int i = start; i < start + k; i++) {
                total += s.charAt(i) - 'a';
            }
            result.append((char) ('a' + total % 26));
        }
        return result.toString();
    }
}
