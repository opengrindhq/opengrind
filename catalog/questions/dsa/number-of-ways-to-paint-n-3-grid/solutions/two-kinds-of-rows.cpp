using namespace std;

class Solution {
public:
    int numOfWays(int n) {
        const long long MOD = 1000000007LL;
        // Paintings so far, counted by their last row: two colors (like R Y R) or three colors (like R Y G).
        long long two = 6, three = 6;
        for (int row = 2; row <= n; row++) {
            // Both new counts are worked out from the old ones before either is replaced.
            long long nextTwo = (3 * two + 2 * three) % MOD;
            long long nextThree = (2 * two + 2 * three) % MOD;
            two = nextTwo;
            three = nextThree;
        }
        long long total = (two + three) % MOD;
        return (int)total;
    }
};
