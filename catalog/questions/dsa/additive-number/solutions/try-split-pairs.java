class Solution {
    public boolean isAdditiveNumber(String num) {
        int n = num.length();
        for (int firstLen = 1; firstLen < n; firstLen++) {
            if (num.charAt(0) == '0' && firstLen > 1) break;
            java.math.BigInteger first = new java.math.BigInteger(num.substring(0, firstLen));
            for (int secondLen = 1; firstLen + secondLen < n; secondLen++) {
                if (num.charAt(firstLen) == '0' && secondLen > 1) break;
                java.math.BigInteger x = first;
                java.math.BigInteger y = new java.math.BigInteger(num.substring(firstLen, firstLen + secondLen));
                int pos = firstLen + secondLen;
                boolean matched = false;
                while (pos < n) {
                    java.math.BigInteger total = x.add(y);
                    String needed = total.toString();
                    if (!num.startsWith(needed, pos)) break;
                    x = y;
                    y = total;
                    pos += needed.length();
                    matched = true;
                }
                if (matched && pos == n) return true;
            }
        }
        return false;
    }
}
