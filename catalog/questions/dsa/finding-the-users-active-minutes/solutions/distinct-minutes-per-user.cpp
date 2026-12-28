#include <map>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findingUsersActiveMinutes(vector<vector<int>>& logs, int k) {
        map<int, set<int>> minutes;
        for (auto& action : logs) {
            int user = action[0], minute = action[1];
            set<int>& seen = minutes[user];
            seen.insert(minute);
        }
        vector<int> answer(k, 0);
        for (auto& entry : minutes) {
            set<int>& active = entry.second;
            int count = active.size();
            // The first item, at index 0, counts users with exactly 1 active minute.
            int place = count - 1;
            answer[place] += 1;
        }
        return answer;
    }
};
