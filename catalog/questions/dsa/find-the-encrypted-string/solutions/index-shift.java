class Solution {
    public String getEncryptedString(String s, int k) {
        int n = s.length();
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < n; i++) {
            int target = i + k;
            int spot = target % n;
            char letter = s.charAt(spot);
            result.append(letter);
        }
        return result.toString();
    }
}
