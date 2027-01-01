class Solution {
public:
    int countExactlyTwoZeroBits(int low, int high) {
        int count = 0;
        int longest = 0;
        for (int rest = high; rest > 0; rest /= 2) {
            longest++;
        }
        for (int length = 3; length <= longest; length++) {
            long long full = (1LL << length) - 1;
            for (int i = 0; i < length - 1; i++) {
                for (int j = i + 1; j < length - 1; j++) {
                    long long first = 1LL << i;
                    long long second = 1LL << j;
                    long long value = full - first - second;
                    if (value >= low && value <= high) {
                        count++;
                    }
                }
            }
        }
        return count;
    }
};
