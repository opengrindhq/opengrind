class Solution {
public:
    int minOperationsToZero(int num1, int num2) {
        for (int count = 0; count <= 60; count++) {
            // What the powers of two must add up to.
            long long rest = num1 - (long long)count * num2;
            int ones = __builtin_popcountll(rest);
            if (ones <= count && count <= rest) return count;
        }
        return -1;
    }
};
