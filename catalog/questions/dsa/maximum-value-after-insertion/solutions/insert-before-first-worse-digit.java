class Solution {
    public String maxValue(String n, int x) {
        char digit = (char) ('0' + x);
        if (n.charAt(0) == '-') {
            // A negative number is largest when its size is smallest.
            for (int i = 1; i < n.length(); i++) {
                if (n.charAt(i) > digit) return n.substring(0, i) + digit + n.substring(i);
            }
        } else {
            for (int i = 0; i < n.length(); i++) {
                if (n.charAt(i) < digit) return n.substring(0, i) + digit + n.substring(i);
            }
        }
        return n + digit;
    }
}
