class Solution {
    public String subStrHash(String s, int power, int modulo, int k, int hashValue) {
        for (int start = 0; start + k <= s.length(); start++) {
            long h = 0, weight = 1;
            for (int t = 0; t < k; t++) {
                if (t > 0) weight = weight * power % modulo;  // each letter weighs power times the one before it
                int at = start + t;
                int value = s.charAt(at) - 'a' + 1;
                long share = value * weight % modulo;
                h = (h + share) % modulo;
            }
            if (h == hashValue) return s.substring(start, start + k);
        }
        return "";
    }
}
