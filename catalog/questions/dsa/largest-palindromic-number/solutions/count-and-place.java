class Solution {
    public String largestPalindromic(String num) {
        int[] counts = new int[10];
        for (char ch : num.toCharArray()) counts[ch - '0']++;
        StringBuilder left = new StringBuilder();
        for (int d = 9; d >= 1; d--) {
            for (int i = 0; i < counts[d] / 2; i++) left.append((char) ('0' + d));
        }
        if (left.length() > 0) {
            for (int i = 0; i < counts[0] / 2; i++) left.append('0');
        }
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
