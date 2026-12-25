class Solution {
    public String toHex(int num) {
        if (num == 0) return "0";
        int pattern = num;  // Java has no unsigned int, so work on the 32 bits themselves
        StringBuilder digits = new StringBuilder();
        while (pattern != 0) {
            int value = pattern & 15;  // the last four bits: what is left over after full sixteens
            char digit = "0123456789abcdef".charAt(value);
            digits.append(digit);
            pattern >>>= 4;  // drops those four bits and fills with zeros, so the loop always ends
        }
        return digits.reverse().toString();
    }
}
