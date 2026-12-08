#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> mostRecentByDepartment(vector<string>& names, vector<string>& departments, vector<int>& last_seen) {
        unordered_map<string, int> best;
        vector<string> order;
        for (int i = 0; i < (int)departments.size(); i++) {
            auto it = best.find(departments[i]);
            if (it == best.end()) {
                best[departments[i]] = i;
                order.push_back(departments[i]);
            } else if (last_seen[i] > last_seen[it->second]) {
                it->second = i;
            }
        }
        vector<string> result;
        for (auto& d : order) {
            result.push_back(names[best[d]]);
        }
        return result;
    }
};
