class Solution {
    public String reverseSquareEvenDigits(int n) {
        String rev = new StringBuilder(Integer.toString(n)).reverse().toString();
        long r = Long.parseLong(rev);
        String s = Long.toString(r * r);
        StringBuilder out = new StringBuilder();
        for (char c : s.toCharArray()) {
            if ("02468".indexOf(c) >= 0) {
                if (out.length() > 0) out.append(' ');
                out.append(c);
            }
        }
        return out.toString();
    }
}
