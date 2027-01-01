#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> countPending(vector<string>& managers, vector<string>& statuses) {
        map<string, int> counts;
        for (size_t i = 0; i < managers.size(); i++) {
            int add = statuses[i] == "pending" ? 1 : 0;
            counts[managers[i]] += add;
        }
        vector<string> out;
        for (auto& entry : counts) {
            out.push_back(entry.first + ":" + to_string(entry.second));
        }
        return out;
    }
};
