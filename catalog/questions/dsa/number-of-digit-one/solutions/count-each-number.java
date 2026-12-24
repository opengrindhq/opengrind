class Solution {
    public int countDigitOne(int n) {
        int total = 0;
        for (int i = 0; i <= n; i++) {
            int ones = 0;  // how many 1s are written in this number
            for (char ch : String.valueOf(i).toCharArray()) {
                if (ch == '1') ones++;
            }
            total += ones;
        }
        return total;
    }
}
