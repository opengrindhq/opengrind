class Solution {
    public boolean hasAllCodes(String s, int k) {
        for (int value = 0; value < (1 << k); value++) {
            char[] bits = new char[k];
            for (int b = 0; b < k; b++) {
                bits[k - 1 - b] = ((value >> b) & 1) == 1 ? '1' : '0';
            }
            String code = new String(bits);
            int at = s.indexOf(code);
            if (at < 0) return false;
        }
        return true;
    }
}
