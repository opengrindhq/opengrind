#include <string>
#include <vector>
#include <unordered_map>
using namespace std;

class Solution {
public:
    bool areSentencesSimilar(vector<string>& sentence1, vector<string>& sentence2,
                             vector<vector<string>>& similarPairs) {
        if (sentence1.size() != sentence2.size()) return false;
        unordered_map<string, string> parent;
        auto find = [&](string w) {
            if (!parent.count(w)) parent[w] = w;
            while (parent[w] != w) {
                parent[w] = parent[parent[w]];
                w = parent[w];
            }
            return w;
        };
        for (auto& p : similarPairs) {
            string rx = find(p[0]);
            string ry = find(p[1]);
            parent[rx] = ry;
        }
        for (size_t i = 0; i < sentence1.size(); i++) {
            if (sentence1[i] != sentence2[i] && find(sentence1[i]) != find(sentence2[i])) return false;
        }
        return true;
    }
};
