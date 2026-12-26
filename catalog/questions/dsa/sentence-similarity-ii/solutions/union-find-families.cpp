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
        auto find = [&](string word) {
            if (!parent.count(word)) parent[word] = word;  // a new word is a family of its own
            while (parent[word] != word) {
                parent[word] = parent[parent[word]];  // halve the path as we go
                word = parent[word];
            }
            return word;
        };
        for (auto& pair : similarPairs) {
            string rootX = find(pair[0]), rootY = find(pair[1]);
            parent[rootX] = rootY;
        }
        for (size_t i = 0; i < sentence1.size(); i++) {
            string& a = sentence1[i];
            string& b = sentence2[i];
            if (a == b) continue;
            string rootA = find(a), rootB = find(b);
            if (rootA != rootB) return false;
        }
        return true;
    }
};
