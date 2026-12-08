class Solution {
    public String toHex(int num) {
        if (num == 0) return "0";
        // The unsigned shift fills with zeros, so a negative number runs through exactly eight digits.
        int bits = num;
        StringBuilder digits = new StringBuilder();
        while (bits != 0) {
            digits.append("0123456789abcdef".charAt(bits & 15));
            bits >>>= 4;
        }
        return digits.reverse().toString();
    }
}
