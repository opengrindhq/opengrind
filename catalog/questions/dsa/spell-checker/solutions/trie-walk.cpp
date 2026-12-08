#include <map>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> spellChecker(vector<string>& dictionary, string query) {
        unordered_set<string> known(dictionary.begin(), dictionary.end());
        if (known.count(query)) return {};
        vector<map<char, int>> edges(1);
        vector<vector<string>> words(1);
        for (const string& word : dictionary) {
            int node = 0;
            for (char ch : word) {
                auto it = edges[node].find(ch);
                if (it == edges[node].end()) {
                    int child = (int)edges.size();
                    edges[node][ch] = child;
                    edges.emplace_back();
                    words.emplace_back();
                    node = child;
                } else {
                    node = it->second;
                }
                words[node].push_back(word);
            }
        }
        int node = 0;
        for (char ch : query) {
            auto it = edges[node].find(ch);
            if (it == edges[node].end()) break;
            node = it->second;
        }
        if (node == 0) return {};
        return words[node];
    }
};
