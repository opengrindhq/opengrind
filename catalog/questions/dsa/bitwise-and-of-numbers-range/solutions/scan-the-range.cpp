class Solution {
public:
    int rangeBitwiseAnd(int left, int right) {
        int result = left;
        // A long, so that value can step past the largest int and end the loop.
        for (long long value = (long long)left + 1; value <= right; value++) {
            result &= (int)value;
        }
        return result;
    }
};
