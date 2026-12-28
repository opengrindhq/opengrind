#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximizeTheProfit(int n, vector<vector<int>>& offers) {
        vector<int> best(n + 1, 0);  // best[k]: the most gold from the first k houses
        for (int end = 0; end < n; end++) {
            best[end + 1] = best[end];  // no accepted offer ends at this house
            for (int i = 0; i < (int)offers.size(); i++) {
                int start = offers[i][0], stop = offers[i][1], gold = offers[i][2];
                if (stop == end) {
                    int take = best[start] + gold;  // the houses before this offer, then the offer
                    best[end + 1] = max(best[end + 1], take);
                }
            }
        }
        return best[n];
    }
};
