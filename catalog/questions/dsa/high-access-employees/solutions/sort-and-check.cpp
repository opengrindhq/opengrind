#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findHighAccessEmployees(vector<vector<string>>& accessTimes) {
        map<string, vector<int>> minutesByName;
        for (auto& entry : accessTimes) {
            const string& stamp = entry[1];
            int hour = stoi(stamp.substr(0, 2)), minute = stoi(stamp.substr(2));
            int minutes = hour * 60 + minute;
            minutesByName[entry[0]].push_back(minutes);
        }
        vector<string> high;
        for (auto it = minutesByName.begin(); it != minutesByName.end(); ++it) {
            vector<int>& times = it->second;
            sort(times.begin(), times.end());
            for (size_t i = 0; i + 2 < times.size(); i++) {
                // Three accesses share a one-hour period when the first and the third are less than 60 minutes apart.
                int earliest = times[i], latest = times[i + 2];
                int span = latest - earliest;
                if (span < 60) {
                    high.push_back(it->first);
                    break;
                }
            }
        }
        return high;
    }
};
