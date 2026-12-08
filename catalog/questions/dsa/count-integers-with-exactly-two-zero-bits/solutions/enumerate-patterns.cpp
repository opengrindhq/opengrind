class Solution {
public:
    int countExactlyTwoZeroBits(int low, int high) {
        int count = 0;
        for (int length = 3; length <= 30; length++) {
            long long full = (1LL << length) - 1;
            for (int i = 0; i < length - 1; i++) {
                for (int j = i + 1; j < length - 1; j++) {
                    long long value = full - (1LL << i) - (1LL << j);
                    if (value >= low && value <= high) {
                        count++;
                    }
                }
            }
        }
        return count;
    }
};
