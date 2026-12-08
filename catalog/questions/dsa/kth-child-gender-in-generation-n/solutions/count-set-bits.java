class Solution {
    public boolean kthChildGender(int n, long k) {
        long x = k - 1;
        int ones = 0;
        while (x > 0) {
            ones += (int) (x & 1);
            x >>= 1;
        }
        return ones % 2 == 0;
    }
}
