#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> groupShifted(vector<string>& strings) {
        map<vector<int>, vector<string>> groups;
        for (const string& word : strings) {
            vector<int> key;
            for (char ch : word) key.push_back((ch - word[0] + 26) % 26);
            groups[key].push_back(word);
        }
        vector<vector<string>> result;
        for (const auto& entry : groups) result.push_back(entry.second);
        return result;
    }
};
