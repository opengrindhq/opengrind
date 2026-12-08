#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> countByFrequency(vector<string>& names) {
        map<string, int> counts;
        for (auto& name : names) counts[name]++;
        map<int, vector<string>> groups;
        for (auto& [name, c] : counts) groups[c].push_back(name);
        vector<vector<string>> result;
        for (auto& [c, group] : groups) result.push_back(group);
        return result;
    }
};
