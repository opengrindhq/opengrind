class Solution {
    public String kthLuckyNumber(int k) {
        long m = k + 1L;
        StringBuilder out = new StringBuilder();
        while (m > 1) {
            out.append((m & 1) == 1 ? '7' : '4');
            m >>= 1;
        }
        return out.reverse().toString();
    }
}
