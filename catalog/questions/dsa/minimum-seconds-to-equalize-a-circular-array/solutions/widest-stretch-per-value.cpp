#include <algorithm>
#include <climits>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSeconds(vector<int>& nums) {
        int n = nums.size();
        map<int, vector<int>> positions;
        for (int i = 0; i < n; i++) {
            positions[nums[i]].push_back(i);
        }
        int best = INT_MAX;
        for (map<int, vector<int>>::iterator it = positions.begin(); it != positions.end(); ++it) {
            const vector<int>& where = it->second;
            int widest = where[0] + n - where.back();
            for (size_t k = 1; k < where.size(); k++) {
                widest = max(widest, where[k] - where[k - 1]);
            }
            best = min(best, widest / 2);
        }
        return best;
    }
};
