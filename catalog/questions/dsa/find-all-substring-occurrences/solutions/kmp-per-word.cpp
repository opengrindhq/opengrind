#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findAllOccurrences(string s, vector<string>& words) {
        vector<vector<int>> result;
        for (const string& word : words) {
            int m = word.size();
            vector<int> fail(m, 0);
            int k = 0;
            for (int i = 1; i < m; i++) {
                while (k > 0 && word[i] != word[k]) k = fail[k - 1];
                if (word[i] == word[k]) k++;
                fail[i] = k;
            }
            vector<int> hits;
            k = 0;
            for (int i = 0; i < (int)s.size(); i++) {
                while (k > 0 && s[i] != word[k]) k = fail[k - 1];
                if (s[i] == word[k]) k++;
                if (k == m) {
                    hits.push_back(i - m + 1);
                    k = fail[k - 1];
                }
            }
            result.push_back(hits);
        }
        return result;
    }
};
