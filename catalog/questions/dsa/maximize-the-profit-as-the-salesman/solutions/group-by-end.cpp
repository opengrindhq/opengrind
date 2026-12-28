#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximizeTheProfit(int n, vector<vector<int>>& offers) {
        vector<vector<pair<int, int>>> endingAt(n);  // endingAt[h]: the offers whose last house is h
        for (auto& offer : offers) {
            endingAt[offer[1]].push_back({offer[0], offer[2]});
        }
        vector<int> best(n + 1, 0);  // best[k]: the most gold from the first k houses
        for (int end = 0; end < n; end++) {
            best[end + 1] = best[end];  // no accepted offer ends at this house
            for (auto& [start, gold] : endingAt[end]) {
                int take = best[start] + gold;  // the houses before this offer, then the offer
                best[end + 1] = max(best[end + 1], take);
            }
        }
        return best[n];
    }
};
