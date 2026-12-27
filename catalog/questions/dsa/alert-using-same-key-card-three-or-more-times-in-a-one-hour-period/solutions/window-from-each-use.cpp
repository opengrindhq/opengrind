#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> alertNames(vector<string>& keyName, vector<string>& keyTime) {
        vector<int> minutes;
        for (string& clock : keyTime) {
            minutes.push_back(stoi(clock.substr(0, 2)) * 60 + stoi(clock.substr(3, 2)));
        }
        set<string> alerted;
        for (size_t i = 0; i < keyName.size(); i++) {
            vector<int> inside;
            for (size_t j = 0; j < keyName.size(); j++) {
                int later = minutes[j] - minutes[i];
                if (keyName[j] == keyName[i] && later >= 0 && later <= 60) inside.push_back(j);
            }
            if (inside.size() >= 3) alerted.insert(keyName[i]);
        }
        return vector<string>(alerted.begin(), alerted.end());
    }
};
