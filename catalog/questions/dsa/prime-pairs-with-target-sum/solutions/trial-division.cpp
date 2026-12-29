#include <vector>
using namespace std;

class Solution {
    // The first number from 2 up that divides v. A prime has only itself.
    int smallestDivisor(int v) {
        if (v < 2) return 0; // 1 is not prime
        for (int d = 2; d * d <= v; d++) {
            if (v % d == 0) return d;
        }
        return v;
    }

public:
    vector<vector<int>> findPrimePairs(int n) {
        vector<vector<int>> pairs;
        for (int x = 1; x <= n / 2; x++) {
            int y = n - x;
            int xDivisor = smallestDivisor(x);
            if (xDivisor == x) {
                int yDivisor = smallestDivisor(y);
                if (yDivisor == y) pairs.push_back({x, y});
            }
        }
        return pairs;
    }
};
