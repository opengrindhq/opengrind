#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int twoCitySchedCost(vector<vector<int>>& costs) {
        int n = costs.size() / 2;
        // Start with everyone in city B, then move the n candidates whose move to city A costs the least extra.
        int total = 0;
        vector<int> extra;
        for (auto& c : costs) {
            total += c[1];
            extra.push_back(c[0] - c[1]);
        }
        sort(extra.begin(), extra.end());
        for (int i = 0; i < n; ++i) {
            total += extra[i];
        }
        return total;
    }
};
