import java.util.Arrays;

class Solution {
    public String maximumOddBinaryNumber(String s) {
        int n = s.length();
        int ones = countOnes(s.toCharArray());
        char[] bits = new char[n];
        Arrays.fill(bits, '1');  // the largest number with n bits, and it is odd
        while (true) {
            int count = countOnes(bits);
            if (count == ones) return new String(bits);
            // Step down to the next odd number: the last bit stays 1, and the bits before it go down by one.
            int i = n - 2;
            while (bits[i] == '0') {
                bits[i] = '1';
                i--;
            }
            bits[i] = '0';
        }
    }

    private int countOnes(char[] bits) {
        int count = 0;
        for (char bit : bits) {
            if (bit == '1') count++;
        }
        return count;
    }
}
