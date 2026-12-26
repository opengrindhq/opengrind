class Solution {
    public char findKthBit(int n, int k) {
        String text = "0";
        for (int round = 1; round < n; round++) {
            StringBuilder right_half = new StringBuilder();
            for (int i = text.length() - 1; i >= 0; i--) {
                right_half.append(text.charAt(i) == '0' ? '1' : '0');
            }
            text = text + "1" + right_half;
        }
        return text.charAt(k - 1);
    }
}
