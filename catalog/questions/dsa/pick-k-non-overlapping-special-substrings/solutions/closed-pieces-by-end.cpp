#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool maxSubstringLength(string s, int k) {
        if (k == 0) return true;
        int n = s.size();
        vector<int> first(26, -1), last(26, -1);
        for (int i = 0; i < n; i++) {
            int c = s[i] - 'a';
            if (first[c] < 0) first[c] = i;
            last[c] = i;
        }
        vector<pair<int, int>> pieces;
        for (int start = 0; start < n; start++) {
            if (first[s[start] - 'a'] != start) continue;
            int end = last[s[start] - 'a'];
            bool valid = true;
            for (int pos = start; pos <= end; pos++) {
                int letter = s[pos] - 'a';
                if (first[letter] < start) {
                    valid = false;
                    break;
                }
                end = max(end, last[letter]);
            }
            if (valid && !(start == 0 && end == n - 1)) pieces.push_back({end, start});
        }
        sort(pieces.begin(), pieces.end());
        int count = 0, lastEnd = -1;
        for (const auto& piece : pieces) {
            if (piece.second > lastEnd) {
                count++;
                lastEnd = piece.first;
            }
        }
        return count >= k;
    }
};
