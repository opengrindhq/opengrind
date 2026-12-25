#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortArrayByParity(vector<int>& nums) {
        vector<pair<int, int>> keyed;
        for (int num : nums) {
            int key = num % 2;  // 0 for even, 1 for odd
            keyed.push_back({key, num});
        }
        vector<pair<int, int>> byKey = keyed;
        stable_sort(byKey.begin(), byKey.end(),
                    [](const pair<int, int>& a, const pair<int, int>& b) { return a.first < b.first; });
        vector<int> result;
        for (const auto& pair : byKey) result.push_back(pair.second);
        return result;
    }
};
