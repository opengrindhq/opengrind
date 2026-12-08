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
            int minutes = stoi(stamp.substr(0, 2)) * 60 + stoi(stamp.substr(2));
            minutesByName[entry[0]].push_back(minutes);
        }
        vector<string> high;
        for (auto it = minutesByName.begin(); it != minutesByName.end(); ++it) {
            vector<int>& times = it->second;
            sort(times.begin(), times.end());
            for (size_t i = 0; i + 2 < times.size(); i++) {
                if (times[i + 2] - times[i] < 60) {
                    high.push_back(it->first);
                    break;
                }
            }
        }
        return high;
    }
};
