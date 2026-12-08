#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(int n) {
        vector<int> best(n + 1, 0);
        for (int v = 1; v <= n; v++) {
            best[v] = max(v, best[v / 2] + best[v / 3] + best[v / 4]);
        }
        return best[n];
    }
};
