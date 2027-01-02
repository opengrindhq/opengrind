#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> exactActiveWindows(vector<vector<int>>& meetings, int x) {
        set<int> moments;
        for (auto& m : meetings) {
            moments.insert(m[0]);
            moments.insert(m[1]);
        }
        vector<int> times(moments.begin(), moments.end());
        vector<vector<int>> result;
        for (size_t i = 0; i + 1 < times.size(); i++) {
            int t = times[i];
            int nxt = times[i + 1];
            int count = 0;
            for (auto& m : meetings) {
                if (m[0] <= t && t < m[1]) count++;
            }
            if (count == x) {
                if (!result.empty() && result.back()[1] == t) result.back()[1] = nxt;
                else result.push_back({t, nxt});
            }
        }
        return result;
    }
};
