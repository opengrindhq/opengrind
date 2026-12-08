#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> synonymousSentences(vector<string>& pairs, vector<string>& sentence) {
        map<string, set<string>> syn;
        for (size_t i = 0; i + 1 < pairs.size(); i += 2) {
            syn[pairs[i]].insert(pairs[i + 1]);
            syn[pairs[i + 1]].insert(pairs[i]);
        }
        vector<string> partial = {""};
        for (const string& w : sentence) {
            set<string> options = {w};
            if (syn.count(w)) options.insert(syn[w].begin(), syn[w].end());
            vector<string> next;
            for (const string& prefix : partial)
                for (const string& opt : options)
                    next.push_back(prefix.empty() ? opt : prefix + " " + opt);
            partial = next;
        }
        set<string> unique(partial.begin(), partial.end());
        return vector<string>(unique.begin(), unique.end());
    }
};
