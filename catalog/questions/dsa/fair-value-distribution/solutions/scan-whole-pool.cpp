#include <map>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignRewards(vector<int>& points, vector<int>& values) {
        map<int, int> groups;
        for (int p : points) groups[p]++;
        unordered_map<int, int> counts;
        for (int v : values) counts[v]++;
        vector<pair<int, int>> pool(counts.begin(), counts.end());
        unordered_map<int, int> chosen;
        int prev = -1;
        for (auto& [score, players] : groups) {
            int best = -1;
            for (int j = 0; j < (int)pool.size(); j++) {
                int value = pool[j].first, copies = pool[j].second;
                if (value > prev && copies >= players) {
                    if (best == -1 || value < pool[best].first) best = j;
                }
            }
            if (best == -1) return {};
            prev = pool[best].first;
            chosen[score] = prev;
        }
        vector<int> result;
        for (int p : points) result.push_back(chosen[p]);
        return result;
    }
};
