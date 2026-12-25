#include <string>
#include <vector>
#include <unordered_map>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool areSentencesSimilar(vector<string>& sentence1, vector<string>& sentence2,
                             vector<vector<string>>& similarPairs) {
        if (sentence1.size() != sentence2.size()) return false;
        unordered_map<string, vector<string>> links;
        for (auto& pair : similarPairs) {
            links[pair[0]].push_back(pair[1]);
            links[pair[1]].push_back(pair[0]);
        }
        for (size_t i = 0; i < sentence1.size(); i++) {
            string& a = sentence1[i];
            string& b = sentence2[i];
            unordered_set<string> seen = {a};  // every position starts its search again
            vector<string> toFollow = {a};
            while (!toFollow.empty() && !seen.count(b)) {
                string word = toFollow.back();
                toFollow.pop_back();
                auto found = links.find(word);
                if (found == links.end()) continue;
                for (const string& near : found->second) {
                    if (seen.insert(near).second) toFollow.push_back(near);
                }
            }
            if (!seen.count(b)) return false;
        }
        return true;
    }
};
