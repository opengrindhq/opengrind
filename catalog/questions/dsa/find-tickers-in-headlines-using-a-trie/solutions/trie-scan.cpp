#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findTickers(vector<string>& companies, vector<string>& tickers, string headline) {
        vector<map<char, int>> trie(1);
        vector<set<string>> ends(1);
        for (size_t k = 0; k < companies.size(); k++) {
            int node = 0;
            for (char c : companies[k]) {
                if (!trie[node].count(c)) {
                    trie[node][c] = trie.size();
                    trie.push_back({});
                    ends.push_back({});
                }
                node = trie[node][c];
            }
            ends[node].insert(tickers[k]);
        }
        vector<char> collected(trie.size(), 0);
        set<string> found;
        for (size_t i = 0; i < headline.size(); i++) {
            int node = 0;
            for (size_t j = i; j < headline.size(); j++) {
                auto it = trie[node].find(headline[j]);
                if (it == trie[node].end()) break;
                node = it->second;
                if (!collected[node]) {
                    collected[node] = 1;
                    found.insert(ends[node].begin(), ends[node].end());
                }
            }
        }
        return vector<string>(found.begin(), found.end());
    }
};
