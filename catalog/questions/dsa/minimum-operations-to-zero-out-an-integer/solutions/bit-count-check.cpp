class Solution {
public:
    int minOperationsToZero(int num1, int num2) {
        for (int count = 0; count <= 60; count++) {
            long long rest = (long long)num1 - (long long)count * num2;
            if (rest >= count && __builtin_popcountll(rest) <= count) return count;
        }
        return -1;
    }
};
