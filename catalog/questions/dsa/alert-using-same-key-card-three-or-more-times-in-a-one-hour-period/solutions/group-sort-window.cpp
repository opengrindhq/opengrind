#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> alertNames(vector<string>& keyName, vector<string>& keyTime) {
        map<string, vector<int>> uses;
        for (size_t i = 0; i < keyName.size(); i++) {
            int hours = stoi(keyTime[i].substr(0, 2));
            int minutes = stoi(keyTime[i].substr(3, 2));
            int minute = hours * 60 + minutes;
            uses[keyName[i]].push_back(minute);
        }
        vector<string> alerted;
        for (auto& entry : uses) {
            vector<int>& times = entry.second;
            sort(times.begin(), times.end());
            for (size_t i = 0; i + 2 < times.size(); i++) {
                int span = times[i + 2] - times[i];
                if (span <= 60) {
                    alerted.push_back(entry.first);
                    break;
                }
            }
        }
        return alerted;
    }
};
