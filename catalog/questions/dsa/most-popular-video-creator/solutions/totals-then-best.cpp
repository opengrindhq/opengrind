#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> mostPopularCreator(vector<string>& creators, vector<string>& ids, vector<int>& views) {
        unordered_map<string, long long> total;
        unordered_map<string, int> best;  // creator -> index of their best video
        for (int i = 0; i < (int)creators.size(); i++) {
            const string& creator = creators[i];
            long long before = total[creator];  // 0 for a new creator
            total[creator] = before + views[i];
            if (!best.count(creator)) best[creator] = i;
            int old = best[creator];
            // More views win. On equal views, the smaller id wins.
            if (views[i] > views[old] || (views[i] == views[old] && ids[i] < ids[old])) best[creator] = i;
        }
        long long top = 0;
        for (auto& entry : total) top = max(top, entry.second);
        vector<vector<string>> answer;
        for (auto& [name, viewsSum] : total) {
            int video = best[name];
            if (viewsSum == top) answer.push_back({name, ids[video]});
        }
        return answer;
    }
};
