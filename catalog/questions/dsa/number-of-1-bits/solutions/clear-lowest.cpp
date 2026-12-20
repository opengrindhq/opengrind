class Solution {
public:
    int hammingWeight(int n) {
        int count = 0;
        while (n != 0) {
            count++;
            int below = n - 1;
            int rest = n & below;
            n = rest;
        }
        return count;
    }
};
