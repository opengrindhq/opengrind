#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> countByFrequency(vector<string>& names) {
        set<string> distinct(names.begin(), names.end());  // each name once, in order
        map<int, vector<string>> groups;
        for (const string& name : distinct) {
            int count = 0;
            for (const string& other : names) {
                if (other == name) count++;
            }
            groups[count].push_back(name);
        }
        vector<vector<string>> result;
        for (auto& [times, group] : groups) result.push_back(group);
        return result;
    }
};
