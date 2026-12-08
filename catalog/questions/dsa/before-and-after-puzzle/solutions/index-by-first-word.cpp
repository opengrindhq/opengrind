#include <map>
#include <set>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> beforeAndAfter(vector<string>& phrases) {
        int n = phrases.size();
        vector<vector<string>> words(n);
        map<string, vector<int>> byFirst;
        for (int j = 0; j < n; j++) {
            istringstream in(phrases[j]);
            string w;
            while (in >> w) words[j].push_back(w);
            byFirst[words[j][0]].push_back(j);
        }
        set<string> merged;
        for (int i = 0; i < n; i++) {
            for (int j : byFirst[words[i].back()]) {
                if (j == i) continue;
                string s = phrases[i];
                for (size_t k = 1; k < words[j].size(); k++) {
                    s += ' ';
                    s += words[j][k];
                }
                merged.insert(s);
            }
        }
        return vector<string>(merged.begin(), merged.end());
    }
};
