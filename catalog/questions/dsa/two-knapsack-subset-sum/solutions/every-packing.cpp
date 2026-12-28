#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPackedWeight(vector<int>& arr, int w1, int w2) {
        // Each entry is one packing: weight in the first knapsack, weight in the second.
        vector<pair<int, int>> packings = {{0, 0}};
        int best = 0;
        for (int x : arr) {
            // Leaving x out keeps every packing on the list. Packing x adds new ones at the end.
            int count = packings.size();
            for (int i = 0; i < count; i++) {
                auto [a, b] = packings[i];
                if (a + x <= w1) {
                    packings.push_back({a + x, b});
                    best = max(best, a + b + x);
                }
                if (b + x <= w2) {
                    packings.push_back({a, b + x});
                    best = max(best, a + b + x);
                }
            }
        }
        return best;
    }
};
