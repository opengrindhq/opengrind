class Solution {
    public int getSum(int a, int b) {
        // An int is 32 bits, and a carry out of the top bit is dropped.
        while (b != 0) {
            int total = a ^ b;
            int carry = (a & b) << 1;
            a = total;
            b = carry;
        }
        return a;
    }
}
