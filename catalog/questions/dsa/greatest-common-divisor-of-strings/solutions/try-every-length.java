class Solution {
    public String gcdOfStrings(String str1, String str2) {
        int n = str1.length(), m = str2.length();
        for (int k = Math.min(n, m); k > 0; k--) {
            String piece = str1.substring(0, k);
            int over1 = n % k, over2 = m % k;
            if (over1 == 0 && over2 == 0) {
                if (piece.repeat(n / k).equals(str1) && piece.repeat(m / k).equals(str2)) {
                    return piece;
                }
            }
        }
        return "";
    }
}
