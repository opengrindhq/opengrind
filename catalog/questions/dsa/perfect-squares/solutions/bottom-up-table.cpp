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
            int smallest = total;  // the fewest squares any box we look back at needs
            for (int square : squares) {
                if (square > total) break;
                int left = total - square;
                smallest = min(smallest, best[left]);
            }
            int fewest = smallest + 1;  // one more for the square taken away
            best[total] = fewest;
        }
        return best[n];
    }
};
