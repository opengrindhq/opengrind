class Solution {
    public String extractDigits(String s) {
        StringBuilder text = new StringBuilder(s);
        int i = 0;
        while (i < text.length()) {
            if (text.charAt(i) >= '0' && text.charAt(i) <= '9') i++;
            else text.deleteCharAt(i);
        }
        return text.toString();
    }
}
