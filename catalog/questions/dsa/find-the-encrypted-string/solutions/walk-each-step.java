class Solution {
    public String getEncryptedString(String s, int k) {
        int n = s.length();
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < n; i++) {
            int spot = i;
            char letter = s.charAt(spot);
            for (int step = 1; step <= k; step++) {
                spot++;
                if (spot == n) {
                    spot = 0;
                }
                letter = s.charAt(spot);
            }
            result.append(letter);
        }
        return result.toString();
    }
}
