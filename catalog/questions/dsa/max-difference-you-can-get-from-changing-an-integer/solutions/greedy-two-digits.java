class Solution {
    public int maxDiff(int num) {
        String s = String.valueOf(num);
        // Largest: the first digit that is not 9 becomes 9, everywhere it appears.
        String high = s;
        char t = '\0';
        for (char c : s.toCharArray()) {
            if (c != '9') {
                t = c;
                break;
            }
        }
        if (t != '\0') high = s.replace(t, '9');
        // Smallest: a leading digit that is not 1 becomes 1; otherwise the first digit that is neither 0 nor 1 becomes 0.
        String low = s;
        if (s.charAt(0) != '1') {
            low = s.replace(s.charAt(0), '1');
        } else {
            char u = '\0';
            for (char c : s.toCharArray()) {
                if (c != '0' && c != '1') {
                    u = c;
                    break;
                }
            }
            if (u != '\0') low = s.replace(u, '0');
        }
        return Integer.parseInt(high) - Integer.parseInt(low);
    }
}
