#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool areSentencesSimilar(vector<string>& sentence1, vector<string>& sentence2, vector<vector<string>>& similarPairs) {
        if (sentence1.size() != sentence2.size()) return false;
        set<pair<string, string>> similar;
        for (auto& p : similarPairs) {
            similar.insert({p[0], p[1]});
            similar.insert({p[1], p[0]});
        }
        for (size_t i = 0; i < sentence1.size(); i++) {
            if (sentence1[i] != sentence2[i] && !similar.count({sentence1[i], sentence2[i]})) return false;
        }
        return true;
    }
};
