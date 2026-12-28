#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findAllOccurrences(string s, vector<string>& words) {
        int n = s.size();
        vector<vector<int>> result;
        for (const string& word : words) {
            int m = word.size();
            int last = n - m;  // the last start that leaves room for the word
            vector<int> hits;
            for (int start = 0; start <= last; start++) {
                int k = 0;
                while (k < m && s[start + k] == word[k]) k++;
                if (k == m) hits.push_back(start);
            }
            result.push_back(hits);
        }
        return result;
    }
};
