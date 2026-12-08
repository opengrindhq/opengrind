using namespace std;

class Solution {
public:
    int countBinaryStrings(int n) {
        const long long MOD = 1000000007LL;
        long long endZero = 1, endOne = 1;
        for (int i = 1; i < n; i++) {
            long long nextZero = (endZero + endOne) % MOD;
            endOne = endZero;
            endZero = nextZero;
        }
        return (int)((endZero + endOne) % MOD);
    }
};
