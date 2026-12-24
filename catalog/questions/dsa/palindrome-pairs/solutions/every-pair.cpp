#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> palindromePairs(vector<string>& words) {
        vector<vector<int>> out;
        for (int i = 0; i < (int)words.size(); i++) {
            for (int j = 0; j < (int)words.size(); j++) {
                if (i != j) {
                    string joined = words[i] + words[j];
                    if (joined == string(joined.rbegin(), joined.rend())) {
                        out.push_back({i, j});
                    }
                }
            }
        }
        return out;
    }
};
