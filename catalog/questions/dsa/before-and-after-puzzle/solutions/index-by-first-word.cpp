#include <set>
#include <sstream>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> beforeAndAfter(vector<string>& phrases) {
        int n = (int)phrases.size();
        vector<vector<string>> words(n);
        unordered_map<string, vector<int>> byFirst;
        for (int i = 0; i < n; i++) {
            istringstream in(phrases[i]);
            string w;
            while (in >> w) words[i].push_back(w);
            byFirst[words[i][0]].push_back(i);
        }
        set<string> merged;
        for (int i = 0; i < n; i++) {
            const string& last = words[i].back();
            const vector<int>& partners = byFirst[last];
            for (int j : partners) {
                if (j == i) continue;
                string joined = phrases[i];
                for (size_t k = 1; k < words[j].size(); k++) {
                    joined += ' ';
                    joined += words[j][k];
                }
                merged.insert(joined);
            }
        }
        return vector<string>(merged.begin(), merged.end());
    }
};
