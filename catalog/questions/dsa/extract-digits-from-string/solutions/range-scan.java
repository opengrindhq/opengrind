class Solution {
    public String extractDigits(String s) {
        StringBuilder out = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (c >= '0' && c <= '9') out.append(c);
        }
        return out.toString();
    }
}
