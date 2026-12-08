#include <map>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findingUsersActiveMinutes(vector<vector<int>>& logs, int k) {
        map<int, set<int>> minutes;
        for (auto& action : logs) {
            minutes[action[0]].insert(action[1]);
        }
        vector<int> answer(k, 0);
        for (auto& entry : minutes) {
            // The first item of the answer counts users with exactly 1 active minute.
            answer[entry.second.size() - 1] += 1;
        }
        return answer;
    }
};
