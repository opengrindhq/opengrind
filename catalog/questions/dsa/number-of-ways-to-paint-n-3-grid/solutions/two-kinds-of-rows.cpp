using namespace std;

class Solution {
public:
    int numOfWays(int n) {
        const long long MOD = 1000000007LL;
        // Counts for one row: rows of two colors (like R Y R) and rows of three colors (like R Y G).
        long long two = 6, three = 6;
        for (int i = 1; i < n; i++) {
            long long nextTwo = (3 * two + 2 * three) % MOD;
            long long nextThree = (2 * two + 2 * three) % MOD;
            two = nextTwo;
            three = nextThree;
        }
        return (int)((two + three) % MOD);
    }
};
