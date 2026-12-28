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
            const string &a = pairs[i], &b = pairs[i + 1];
            syn[a].insert(b);
            syn[b].insert(a);
        }

        vector<string> partial = {""};
        for (const string& w : sentence) {
            // A set, so a repeated pair doesn't multiply the work.
            set<string> options = {w};
            if (syn.count(w)) options.insert(syn[w].begin(), syn[w].end());
            vector<string> grown;
            for (const string& prefix : partial)
                for (const string& opt : options)
                    grown.push_back(prefix.empty() ? opt : prefix + " " + opt);
            partial = grown;
        }

        set<string> answer(partial.begin(), partial.end());
        return vector<string>(answer.begin(), answer.end());
    }
};
