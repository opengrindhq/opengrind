#include <deque>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> allowRequests(vector<int>& userIds, vector<int>& times, int limit, int window) {
        unordered_map<int, deque<int>> history;
        unordered_set<int> refused;
        vector<bool> answers;
        for (size_t i = 0; i < userIds.size(); i++) {
            int user = userIds[i];
            int now = times[i];
            if (refused.count(user)) {
                answers.push_back(false);
                continue;
            }
            deque<int>& recent = history[user];
            while (!recent.empty() && recent.front() <= now - window) {
                recent.pop_front();
            }
            recent.push_back(now);
            bool allowed = (int)recent.size() <= limit;
            if (!allowed) {
                refused.insert(user);
            }
            answers.push_back(allowed);
        }
        return answers;
    }
};
