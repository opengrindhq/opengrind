#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minStickers(vector<string>& stickers, string target) {
        counts.clear();
        memo.clear();
        for (const string& sticker : stickers) {
            vector<int> have(26, 0);
            for (char ch : sticker) have[ch - 'a']++;
            counts.push_back(have);
        }
        return fewest(target);
    }

private:
    vector<vector<int>> counts;
    map<string, int> memo;  // letters missing -> fewest stickers, or -1 if they can't be covered

    // The letters still missing after one sticker, in sorted order.
    string cut(const string& letters, const vector<int>& have) {
        vector<int> need(26, 0);
        for (char ch : letters) need[ch - 'a']++;
        string rest;
        for (int k = 0; k < 26; k++) rest += string(max(0, need[k] - have[k]), (char)('a' + k));
        return rest;
    }

    int fewest(const string& remaining) {
        if (remaining.empty()) return 0;
        auto known = memo.find(remaining);
        if (known != memo.end()) return known->second;
        char first = remaining[0];
        int best = -1;
        // Some sticker in any answer supplies the first missing letter, so only those need trying.
        for (const vector<int>& have : counts) {
            if (have[first - 'a'] == 0) continue;
            string rest = cut(remaining, have);
            int after = fewest(rest);  // stickers still needed after this one
            if (after != -1) {
                int count = after + 1;
                if (best == -1 || count < best) best = count;
            }
        }
        memo[remaining] = best;
        return best;
    }
};
