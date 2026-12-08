#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> groupAnagrams(vector<string>& strs) {
        map<vector<int>, vector<string>> groups;
        for (const string& word : strs) {
            vector<int> counts(26, 0);
            for (char ch : word) {
                counts[ch - 'a']++;
            }
            groups[counts].push_back(word);
        }
        vector<vector<string>> result;
        for (auto& entry : groups) {
            result.push_back(entry.second);
        }
        return result;
    }
};
