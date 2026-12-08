#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindrome(vector<string>& words) {
        unordered_map<string, int> counts;
        for (const string& w : words) counts[w]++;
        int total = 0;
        bool hasMiddle = false;
        for (const auto& entry : counts) {
            const string& w = entry.first;
            int c = entry.second;
            string r(w.rbegin(), w.rend());
            if (w == r) {
                total += (c / 2) * 4;
                if (c % 2 == 1) hasMiddle = true;
            } else if (w < r) {
                auto it = counts.find(r);
                int other = (it == counts.end()) ? 0 : it->second;
                total += min(c, other) * 4;
            }
        }
        return total + (hasMiddle ? 2 : 0);
    }
};
