#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

// Larger counts first.
static bool byCount(const pair<int, int>& a, const pair<int, int>& b) {
    return a.second > b.second;
}

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        int n = nums.size();
        int sizes[2] = {(n + 1) / 2, n / 2};
        vector<pair<int, int>> top[2];  // (value, count) of the two most common values at each parity
        for (int p = 0; p < 2; p++) {
            map<int, int> counts;
            for (int i = p; i < n; i += 2) counts[nums[i]]++;
            for (map<int, int>::iterator it = counts.begin(); it != counts.end(); ++it)
                top[p].push_back(make_pair(it->first, it->second));
            sort(top[p].begin(), top[p].end(), byCount);
            if (top[p].size() > 2) top[p].resize(2);
            while (top[p].size() < 2) top[p].push_back(make_pair(-1, 0));
        }
        int result = n;
        for (int a = 0; a < 2; a++) {
            for (int b = 0; b < 2; b++) {
                int evenChanges = sizes[0] - top[0][a].second;
                int oddChanges = sizes[1] - top[1][b].second;
                int changes = evenChanges + oddChanges;
                if (top[0][a].first != top[1][b].first) result = min(result, changes);
            }
        }
        return result;
    }
};
