#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPairsByDistance(int n, int x, int y) {
        vector<int> counts(n, 0);
        for (int a = 1; a <= n; a++) {
            for (int b = a + 1; b <= n; b++) {
                int walk = b - a;
                int cross = min(abs(a - x) + 1 + abs(b - y), abs(a - y) + 1 + abs(b - x));
                counts[min(walk, cross) - 1] += 2;
            }
        }
        return counts;
    }
};
