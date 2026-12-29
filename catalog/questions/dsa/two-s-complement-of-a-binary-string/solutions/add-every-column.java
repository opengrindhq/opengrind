class Solution {
    public String twosComplement(String s) {
        String out = "";
        int carry = 1;  // the one to add
        for (int i = s.length() - 1; i >= 0; i--) {
            int flipped = s.charAt(i) == '0' ? 1 : 0;
            int total = flipped + carry;
            int digit = total % 2;
            carry = total / 2;
            out = digit + out;
        }
        return out;
    }
}
