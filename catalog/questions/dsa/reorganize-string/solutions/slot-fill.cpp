#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reorganizeString(string s) {
        int n = s.size();
        vector<int> counts(26, 0);
        for (char c : s) {
            counts[c - 'a']++;
        }
        int most = *max_element(counts.begin(), counts.end());
        if (most > (n + 1) / 2) {
            return "";
        }
        // Letters ordered by how often they appear, most common first.
        vector<int> order(26);
        for (int i = 0; i < 26; i++) {
            order[i] = i;
        }
        sort(order.begin(), order.end(), [&](int x, int y) { return counts[x] > counts[y]; });
        string out(n, ' ');
        int slot = 0;
        for (int letter : order) {
            for (int t = 0; t < counts[letter]; t++) {
                out[slot] = (char)('a' + letter);
                slot += 2;
                if (slot >= n) {
                    slot = 1;
                }
            }
        }
        return out;
    }
};
