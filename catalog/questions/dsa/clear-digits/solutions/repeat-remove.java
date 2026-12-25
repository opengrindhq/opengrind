class Solution {
    public String clearDigits(String s) {
        StringBuilder chars = new StringBuilder(s);
        while (true) {
            int d = 0;
            while (d < chars.length() && !Character.isDigit(chars.charAt(d))) {
                d++;
            }
            if (d == chars.length()) {
                return chars.toString();
            }
            int j = d - 1;
            while (j >= 0 && Character.isDigit(chars.charAt(j))) {
                j--;
            }
            if (j >= 0) {
                chars.deleteCharAt(j);
                d--;
            }
            chars.deleteCharAt(d);
        }
    }
}
