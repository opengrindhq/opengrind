#include <algorithm>
#include <map>
#include <queue>
#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> watchedVideosByFriends(vector<vector<string>>& watchedVideos, vector<vector<int>>& friends, int id, int level) {
        int n = friends.size();
        vector<int> steps(n, -1);
        steps[id] = 0;
        queue<int> pending;
        pending.push(id);
        while (!pending.empty()) {
            int person = pending.front();
            pending.pop();
            if (steps[person] == level) continue;
            for (int other : friends[person]) {
                if (steps[other] == -1) {
                    steps[other] = steps[person] + 1;
                    pending.push(other);
                }
            }
        }
        map<string, int> counts;
        for (int person = 0; person < n; person++) {
            if (steps[person] != level) continue;
            set<string> once(watchedVideos[person].begin(), watchedVideos[person].end());
            for (const string& video : once) counts[video]++;
        }
        vector<pair<int, string>> ranked;
        for (map<string, int>::iterator it = counts.begin(); it != counts.end(); ++it) {
            ranked.push_back(make_pair(it->second, it->first));
        }
        sort(ranked.begin(), ranked.end());
        vector<string> answer;
        for (size_t i = 0; i < ranked.size(); i++) answer.push_back(ranked[i].second);
        return answer;
    }
};
