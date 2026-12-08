class Solution {
    public int[] splitIntoFibonacci(String num) {
        final long LIMIT = 2147483648L;  // 2^31
        int n = num.length();
        // A number below 2^31 has at most 10 digits, so longer pieces are never tried.
        for (int firstLen = 1; firstLen <= n && firstLen <= 10; firstLen++) {
            if (firstLen > 1 && num.charAt(0) == '0') break;
            long first = Long.parseLong(num.substring(0, firstLen));
            if (first >= LIMIT) break;
            for (int secondLen = 1; firstLen + secondLen <= n && secondLen <= 10; secondLen++) {
                if (secondLen > 1 && num.charAt(firstLen) == '0') break;
                long second = Long.parseLong(num.substring(firstLen, firstLen + secondLen));
                if (second >= LIMIT) break;
                List<Long> seq = new ArrayList<>();
                seq.add(first);
                seq.add(second);
                int pos = firstLen + secondLen;
                // The first two numbers force the rest of the chain. Keep going while the string agrees.
                while (pos < n) {
                    long nxt = seq.get(seq.size() - 1) + seq.get(seq.size() - 2);
                    if (nxt >= LIMIT) break;
                    String text = Long.toString(nxt);
                    if (!num.startsWith(text, pos)) break;
                    seq.add(nxt);
                    pos += text.length();
                }
                if (pos == n && seq.size() >= 3) {
                    int[] out = new int[seq.size()];
                    for (int t = 0; t < out.length; t++) {
                        out[t] = (int) (long) seq.get(t);
                    }
                    return out;
                }
            }
        }
        return new int[0];
    }
}
