#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> filterRestaurants(vector<vector<int>>& restaurants, int veganFriendly, int maxPrice, int maxDistance) {
        vector<vector<int>> kept;
        for (const auto& r : restaurants) {
            bool veganOk = veganFriendly == 0 || r[2] == 1;
            if (veganOk && r[3] <= maxPrice && r[4] <= maxDistance) kept.push_back(r);
        }
        sort(kept.begin(), kept.end(), [](const vector<int>& a, const vector<int>& b) {
            if (a[1] != b[1]) return a[1] > b[1];
            return a[0] > b[0];
        });
        vector<int> ids;
        for (const auto& r : kept) ids.push_back(r[0]);
        return ids;
    }
};
