#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximizeTheProfit(int n, vector<vector<int>>& offers) {
        vector<vector<pair<int, int>>> endingAt(n);
        for (auto& offer : offers) {
            endingAt[offer[1]].push_back({offer[0], offer[2]});
        }
        vector<int> best(n + 1, 0);
        for (int end = 0; end < n; end++) {
            best[end + 1] = best[end];
            for (auto& [start, gold] : endingAt[end]) {
                best[end + 1] = max(best[end + 1], best[start] + gold);
            }
        }
        return best[n];
    }
};
