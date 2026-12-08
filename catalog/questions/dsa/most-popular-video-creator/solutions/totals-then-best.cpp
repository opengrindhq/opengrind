#include <algorithm>
#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> mostPopularCreator(vector<string>& creators, vector<string>& ids, vector<int>& views) {
        map<string, long long> total;
        // The smallest key wins: the most views (negated), then the smallest id.
        map<string, pair<int, string>> best;
        for (size_t i = 0; i < creators.size(); i++) {
            total[creators[i]] += views[i];
            pair<int, string> key(-views[i], ids[i]);
            if (!best.count(creators[i]) || key < best[creators[i]]) best[creators[i]] = key;
        }
        long long top = 0;
        for (auto& entry : total) top = max(top, entry.second);
        vector<vector<string>> answer;
        for (auto& entry : total)
            if (entry.second == top) answer.push_back({entry.first, best[entry.first].second});
        return answer;
    }
};
