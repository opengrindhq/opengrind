#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> countByFrequency(vector<string>& names) {
        map<string, int> counts;  // keeps the names in order, so each group is built already sorted
        for (auto& name : names) counts[name]++;
        map<int, vector<string>> groups;
        for (auto& [name, count] : counts) groups[count].push_back(name);
        vector<vector<string>> result;
        for (auto& [count, group] : groups) result.push_back(group);
        return result;
    }
};
