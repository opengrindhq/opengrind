#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSubstring(string s, vector<string>& words) {
        int k = words[0].size();
        int m = words.size();
        int n = s.size();
        int total = k * m;  // the length of a joined run
        unordered_map<string, int> want;
        for (const string& w : words) want[w]++;
        vector<int> result;
        for (int start = 0; start + total <= n; start++) {
            vector<string> pieces;
            for (int j = 0; j < m; j++) pieces.push_back(s.substr(start + j * k, k));
            unordered_map<string, int> seen;
            for (const string& piece : pieces) seen[piece]++;
            if (seen == want) result.push_back(start);
        }
        return result;
    }
};
