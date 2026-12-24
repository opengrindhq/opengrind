class Solution {
    public boolean isAdditiveNumber(String num) {
        int n = num.length();
        for (int firstLen = 1; firstLen < n; firstLen++) {
            if (num.charAt(0) == '0' && firstLen > 1) break;
            for (int secondLen = 1; firstLen + secondLen < n; secondLen++) {
                if (num.charAt(firstLen) == '0' && secondLen > 1) break;
                java.math.BigInteger x = new java.math.BigInteger(num.substring(0, firstLen));
                java.math.BigInteger y = new java.math.BigInteger(num.substring(firstLen, firstLen + secondLen));
                int pos = firstLen + secondLen;
                boolean matched = false;
                while (pos < n) {
                    java.math.BigInteger sum = x.add(y);
                    String needed = sum.toString();
                    if (!num.startsWith(needed, pos)) break;
                    x = y;
                    y = sum;
                    pos += needed.length();
                    matched = true;
                }
                if (matched && pos == n) return true;
            }
        }
        return false;
    }
}
