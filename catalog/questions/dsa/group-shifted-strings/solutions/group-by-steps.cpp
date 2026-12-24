#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> groupShifted(vector<string>& strings) {
        unordered_map<string, vector<string>> groups;
        for (const string& word : strings) {
            int start = word[0] - 'a';
            string key;
            for (char ch : word) {
                int place = ch - 'a';
                int gap = place - start;
                int step = (gap + 26) % 26;  // % keeps the minus sign in C++, so add 26 first
                key += to_string(step) + ",";  // the comma keeps 1, 11 apart from 11, 1
            }
            groups[key].push_back(word);
        }
        vector<vector<string>> result;
        for (const auto& entry : groups) result.push_back(entry.second);
        return result;
    }
};
