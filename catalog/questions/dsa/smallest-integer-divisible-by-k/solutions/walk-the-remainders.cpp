class Solution {
public:
    int smallestRepunitDivByK(int k) {
        // Only what is left over after dividing by k is kept, never the repunit itself.
        int rest = 0;
        for (int length = 1; length <= k; length++) {
            int total = rest * 10 + 1;
            rest = total % k;
            if (rest == 0) return length;
        }
        return -1;
    }
};
