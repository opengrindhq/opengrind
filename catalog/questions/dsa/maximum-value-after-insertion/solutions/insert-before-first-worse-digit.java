class Solution {
    public String maxValue(String n, int x) {
        char digit = (char) ('0' + x);
        boolean negative = n.charAt(0) == '-';
        int start = negative ? 1 : 0;
        for (int i = start; i < n.length(); i++) {
            // A negative number is largest when its size is smallest, so there a bigger digit is the worse one.
            boolean worse = negative ? n.charAt(i) > digit : n.charAt(i) < digit;
            if (worse) {
                return n.substring(0, i) + digit + n.substring(i);
            }
        }
        return n + digit;
    }
}
