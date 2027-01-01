class Solution {
    public int countExactlyTwoZeroBits(int low, int high) {
        int count = 0;
        for (int x = low; x <= high; x++) {
            String binary = Integer.toBinaryString(x);
            int zeros = 0;
            for (char digit : binary.toCharArray()) {
                if (digit == '0') {
                    zeros++;
                }
            }
            if (zeros == 2) {
                count++;
            }
        }
        return count;
    }
}
