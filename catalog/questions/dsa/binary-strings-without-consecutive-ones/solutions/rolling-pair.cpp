using namespace std;

class Solution {
public:
    int countBinaryStrings(int n) {
        const long long MOD = 1000000007LL;
        // Counts for length 1: the strings 0 and 1.
        long long endingZero = 1, endingOne = 1;
        for (int length = 2; length <= n; length++) {
            long long newZero = (endingZero + endingOne) % MOD;
            long long newOne = endingZero;
            endingZero = newZero;
            endingOne = newOne;
        }
        long long total = (endingZero + endingOne) % MOD;
        return (int) total;
    }
};
