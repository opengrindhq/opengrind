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
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;
        for (size_t end = 1; end <= n; end++) {
            for (size_t len = 1; len <= min(longest, end); len++) {
                if (allowed.count(word.substr(end - len, len))) {
                    ways[end] = (ways[end] + ways[end - len]) % MOD;
                }
            }
        }
        return (int)ways[n];
    }
};
