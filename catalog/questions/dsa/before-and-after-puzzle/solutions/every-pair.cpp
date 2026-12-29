#include <set>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> beforeAndAfter(vector<string>& phrases) {
        int n = (int)phrases.size();
        vector<vector<string>> words(n);
        for (int i = 0; i < n; i++) {
            istringstream in(phrases[i]);
            string w;
            while (in >> w) words[i].push_back(w);
        }
        set<string> merged;
        for (int i = 0; i < n; i++) {
            const string& last = words[i].back();
            for (int j = 0; j < n; j++) {
                if (j != i && words[j][0] == last) {
                    string joined = phrases[i];
                    for (size_t k = 1; k < words[j].size(); k++) {
                        joined += ' ';
                        joined += words[j][k];
                    }
                    merged.insert(joined);
                }
            }
        }
        return vector<string>(merged.begin(), merged.end());
    }
};
