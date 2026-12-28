#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countFormations(string word, vector<string>& symbols) {
        const long long MOD = 1000000007LL;
        unordered_set<string> allowed(symbols.begin(), symbols.end());
        size_t longest = 0;
        for (const string& s : symbols) longest = max(longest, s.size());
        size_t n = word.size();
        // ways[k]: in how many ways the first k letters can be built
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;  // one way to build nothing
        for (size_t end = 1; end <= n; end++) {
            for (size_t length = 1; length <= min(longest, end); length++) {
                size_t start = end - length;
                string piece = word.substr(start, length);
                if (allowed.count(piece)) {
                    ways[end] = (ways[end] + ways[start]) % MOD;
                }
            }
        }
        return (int)ways[n];
    }
};
