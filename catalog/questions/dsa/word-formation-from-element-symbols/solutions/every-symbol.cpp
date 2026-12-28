#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countFormations(string word, vector<string>& symbols) {
        unordered_set<string> allowed(symbols.begin(), symbols.end());
        int longest = 0;
        for (const string& s : symbols) longest = max(longest, (int)s.size());
        return (int)countFrom(0, word, allowed, longest);
    }

private:
    static constexpr long long MOD = 1000000007LL;

    long long countFrom(int start, const string& word, const unordered_set<string>& allowed, int longest) {
        // In how many ways can the letters from start to the end be built?
        int n = word.size();
        if (start == n) return 1;  // nothing is left: this way is finished
        long long total = 0;
        for (int length = 1; length <= min(longest, n - start); length++) {
            string piece = word.substr(start, length);
            if (allowed.count(piece)) {
                long long rest = countFrom(start + length, word, allowed, longest);
                total = (total + rest) % MOD;
            }
        }
        return total;
    }
};
