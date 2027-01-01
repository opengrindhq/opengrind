#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> countPending(vector<string>& managers, vector<string>& statuses) {
        set<string> names(managers.begin(), managers.end());
        vector<string> answer;
        for (const string& name : names) {
            int pending = 0;
            for (size_t i = 0; i < managers.size(); i++) {
                if (managers[i] == name && statuses[i] == "pending") pending++;
            }
            answer.push_back(name + ":" + to_string(pending));
        }
        return answer;
    }
};
