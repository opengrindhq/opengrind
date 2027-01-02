#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignRewards(vector<int>& points, vector<int>& values) {
        map<int, int> groups, counts;
        for (int p : points) groups[p]++;
        for (int v : values) counts[v]++;
        vector<pair<int, int>> pool(counts.begin(), counts.end());
        map<int, int> chosen;
        int prev = -1;
        size_t j = 0;
        for (auto& [score, players] : groups) {
            while (j < pool.size()) {
                int value = pool[j].first, copies = pool[j].second;
                if (value > prev && copies >= players) break;
                j++;
            }
            if (j == pool.size()) return {};
            prev = pool[j].first;
            chosen[score] = prev;
            j++;
        }
        vector<int> result;
        for (int p : points) result.push_back(chosen[p]);
        return result;
    }
};
