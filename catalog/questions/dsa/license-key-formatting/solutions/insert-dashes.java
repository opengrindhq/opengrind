class Solution {
    public String licenseKeyFormatting(String s, int k) {
        StringBuilder cleaned = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (c != '-') cleaned.append(Character.toUpperCase(c));
        }
        String key = cleaned.toString();
        int pos = key.length() - k;
        while (pos > 0) {
            key = key.substring(0, pos) + "-" + key.substring(pos);  // a new string: every character is copied
            pos -= k;
        }
        return key;
    }
}
