#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numSquares(int n) {
        vector<int> squares;
        for (int k = 1; k * k <= n; k++) squares.push_back(k * k);
        vector<int> best(n + 1, 0);
        for (int total = 1; total <= n; total++) {
            int fewest = total;  // all ones always works
            for (int s : squares) {
                if (s > total) break;
                fewest = min(fewest, best[total - s] + 1);
            }
            best[total] = fewest;
        }
        return best[n];
    }
};
