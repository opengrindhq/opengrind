class Solution {
    public int bitwiseComplement(int n) {
        String bits = Integer.toBinaryString(n);  // n in binary, with no leading zeros; 0 gives "0"
        StringBuilder flipped = new StringBuilder();
        for (char bit : bits.toCharArray()) {
            char opposite = bit == '0' ? '1' : '0';
            flipped.append(opposite);
        }
        return Integer.parseInt(flipped.toString(), 2);
    }
}
