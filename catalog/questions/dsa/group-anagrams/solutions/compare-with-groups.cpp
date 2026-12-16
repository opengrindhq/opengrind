#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    string sorted(string word) {
        sort(word.begin(), word.end());
        return word;
    }

public:
    vector<vector<string>> groupAnagrams(vector<string>& strs) {
        vector<vector<string>> groups;
        for (const string& word : strs) {
            bool joined = false;
            for (auto& group : groups) {
                if (sorted(group[0]) == sorted(word)) {
                    group.push_back(word);
                    joined = true;
                    break;
                }
            }
            if (!joined) {
                groups.push_back({word});
            }
        }
        return groups;
    }
};
