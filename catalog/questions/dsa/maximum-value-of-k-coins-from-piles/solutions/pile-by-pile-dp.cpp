#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxValueOfCoins(vector<vector<int>>& piles, int k) {
        // best[j]: the most value from the piles seen so far, taking at most j coins
        vector<int> best(k + 1, 0);
        for (auto& pile : piles) {
            // prefix[t] is the value of the top t coins. Only k coins can ever be taken.
            vector<int> prefix(1, 0);
            for (int i = 0; i < (int)pile.size() && i < k; i++) {
                prefix.push_back(prefix[i] + pile[i]);
            }
            vector<int> prev = best; // best now starts as taking none of this pile
            for (int j = 1; j <= k; j++) {
                for (int t = 1; t < (int)prefix.size() && t <= j; t++) {
                    int rest = j - t; // coins left for the piles before
                    int total = prev[rest] + prefix[t];
                    best[j] = max(best[j], total);
                }
            }
        }
        return best[k];
    }
};
