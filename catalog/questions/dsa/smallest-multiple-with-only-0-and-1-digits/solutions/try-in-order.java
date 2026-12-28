class Solution {
    public String smallestBinaryMultiple(int n) {
        long count = 0;
        while (true) {
            count++;
            String number = Long.toBinaryString(count);
            // Divide digit by digit: the number can be too long for an integer.
            int rest = 0;
            for (char digit : number.toCharArray()) {
                rest = (10 * rest + (digit - '0')) % n;
            }
            if (rest == 0) {
                return number;
            }
        }
    }
}
