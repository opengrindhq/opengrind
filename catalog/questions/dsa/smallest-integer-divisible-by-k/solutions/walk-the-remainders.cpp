class Solution {
public:
    int smallestRepunitDivByK(int k) {
        // Only the value modulo k matters: the next repunit is this one times 10 plus 1.
        int rest = 0;
        for (int length = 1; length <= k; length++) {
            rest = (rest * 10 + 1) % k;
            if (rest == 0) return length;
        }
        return -1;
    }
};
