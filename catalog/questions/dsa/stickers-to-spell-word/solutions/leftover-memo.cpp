#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minStickers(vector<string>& stickers, string target) {
        vector<vector<int>> counts;
        for (const string& word : stickers) {
            vector<int> c(26, 0);
            for (char ch : word) c[ch - 'a']++;
            counts.push_back(c);
        }
        return fewest(target, counts);
    }

private:
    map<string, int> memo;

    int fewest(const string& remaining, const vector<vector<int>>& counts) {
        if (remaining.empty()) return 0;
        auto found = memo.find(remaining);
        if (found != memo.end()) return found->second;
        int best = -1;
        for (const vector<int>& c : counts) {
            if (c[remaining[0] - 'a'] == 0) continue;
            vector<int> need(26, 0);
            for (char ch : remaining) need[ch - 'a']++;
            string rest;
            for (int k = 0; k < 26; k++) {
                need[k] = max(0, need[k] - c[k]);
                rest += string(need[k], (char)('a' + k));
            }
            int sub = fewest(rest, counts);
            if (sub != -1 && (best == -1 || sub + 1 < best)) best = sub + 1;
        }
        memo[remaining] = best;
        return best;
    }
};
