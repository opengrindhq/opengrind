#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> mostRecentByDepartment(vector<string>& names, vector<string>& departments, vector<int>& last_seen) {
        unordered_map<string, int> best;
        vector<string> order;  // an unordered_map forgets which department came first
        for (int i = 0; i < (int)departments.size(); i++) {
            const string& dept = departments[i];
            auto it = best.find(dept);
            int holder = it == best.end() ? -1 : it->second;
            if (holder == -1) {
                order.push_back(dept);
            }
            if (holder == -1 || last_seen[i] > last_seen[holder]) {
                best[dept] = i;
            }
        }
        vector<string> result;
        for (auto& dept : order) {
            result.push_back(names[best[dept]]);
        }
        return result;
    }
};
