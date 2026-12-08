#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignRewards(vector<int>& points, vector<int>& values) {
        map<int, int> need, pool;
        for (int p : points) need[p]++;
        for (int v : values) pool[v]++;
        vector<pair<int, int>> avail(pool.begin(), pool.end());
        map<int, int> chosen;
        int prev = -1;
        size_t j = 0;
        for (auto& g : need) {
            while (j < avail.size() && (avail[j].first <= prev || avail[j].second < g.second)) j++;
            if (j == avail.size()) return {};
            prev = avail[j].first;
            chosen[g.first] = prev;
            j++;
        }
        vector<int> out;
        for (int p : points) out.push_back(chosen[p]);
        return out;
    }
};
