class Solution {
    public String largestPalindromic(String num) {
        int[] counts = new int[10];
        for (char ch : num.toCharArray()) {
            int digit = ch - '0';
            counts[digit]++;
        }
        // A pair puts one copy on each side, so the left half gets half of the copies, larger digits first.
        StringBuilder left = new StringBuilder();
        for (int d = 9; d >= 1; d--) {
            for (int i = 0; i < counts[d] / 2; i++) left.append((char) ('0' + d));
        }
        // Pairs of zeros go in only when another digit already stands in front of them.
        int zeroPairs = counts[0] / 2;
        if (left.length() > 0) {
            for (int i = 0; i < zeroPairs; i++) left.append('0');
        }
        // The middle takes one spare copy: the largest digit with an odd count.
        String middle = "";
        for (int d = 9; d >= 0; d--) {
            if (counts[d] % 2 == 1) {
                middle = String.valueOf((char) ('0' + d));
                break;
            }
        }
        if (left.length() == 0) return middle.isEmpty() ? "0" : middle;
        String right = new StringBuilder(left).reverse().toString();
        return left.toString() + middle + right;
    }
}
