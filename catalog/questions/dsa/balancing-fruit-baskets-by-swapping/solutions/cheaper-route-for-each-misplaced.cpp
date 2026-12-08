#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& basket1, vector<int>& basket2) {
        map<int, int> diff;
        for (int c : basket1) diff[c]++;
        for (int c : basket2) diff[c]--;
        vector<int> misplaced;
        for (const auto& entry : diff) {
            int d = entry.second;
            if (d % 2 != 0) return -1;
            for (int t = 0; t < (d < 0 ? -d : d) / 2; t++) misplaced.push_back(entry.first);
        }
        if (misplaced.empty()) return 0;
        long long cheapest = min(*min_element(basket1.begin(), basket1.end()),
                                 *min_element(basket2.begin(), basket2.end()));
        sort(misplaced.begin(), misplaced.end());
        long long cost = 0;
        for (size_t i = 0; i < misplaced.size() / 2; i++) {
            cost += min((long long)misplaced[i], 2 * cheapest);
        }
        return cost;
    }
};
