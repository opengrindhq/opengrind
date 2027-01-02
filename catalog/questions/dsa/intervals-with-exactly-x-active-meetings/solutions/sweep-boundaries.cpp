#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> exactActiveWindows(vector<vector<int>>& meetings, int x) {
        map<int, int> deltas;
        for (auto& m : meetings) {
            deltas[m[0]] += 1;
            deltas[m[1]] -= 1;
        }
        vector<int> times;
        for (auto& entry : deltas) times.push_back(entry.first);
        vector<vector<int>> result;
        int count = 0;
        for (size_t i = 0; i + 1 < times.size(); i++) {
            int t = times[i];
            int nxt = times[i + 1];
            int change = deltas[t];
            count += change;
            if (count == x) {
                if (!result.empty() && result.back()[1] == t) result.back()[1] = nxt;
                else result.push_back({t, nxt});
            }
        }
        return result;
    }
};
