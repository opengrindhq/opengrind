class Solution {
    public String removeKdigits(String num, int k) {
        StringBuilder kept = new StringBuilder();
        for (char digit : num.toCharArray()) {
            while (k > 0 && kept.length() > 0 && kept.charAt(kept.length() - 1) > digit) {
                kept.deleteCharAt(kept.length() - 1);
                k--;
            }
            kept.append(digit);
        }
        int keep = kept.length() - k;
        int start = 0;
        while (start < keep && kept.charAt(start) == '0') start++;
        String smallest = kept.substring(start, keep);
        return smallest.isEmpty() ? "0" : smallest;
    }
}
