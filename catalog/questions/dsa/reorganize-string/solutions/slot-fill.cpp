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
        int limit = (n + 1) / 2;  // one copy for each pair of places, and one for a place left over
        if (most > limit) {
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
        // Most common letter first. Places 0, 2, 4, ... are filled before places 1, 3, 5, ...
        for (int letter : order) {
            for (int copy = 0; copy < counts[letter]; copy++) {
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
