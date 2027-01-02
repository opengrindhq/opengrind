class Solution {
    public String extractDigits(String s) {
        StringBuilder text = new StringBuilder(s);
        int i = 0;
        while (i < text.length()) {
            char ch = text.charAt(i);
            if (ch >= '0' && ch <= '9') i++;
            else text.deleteCharAt(i);
        }
        return text.toString();
    }
}
