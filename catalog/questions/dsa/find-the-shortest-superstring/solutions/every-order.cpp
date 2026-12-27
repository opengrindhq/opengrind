#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestSuperstring(vector<string>& words) {
        int n = words.size();
        // The longest end of a that is also the start of b. No word is a piece of another, so a full word never counts.
        auto overlap = [&](const string& a, const string& b) {
            for (int k = (int)min(a.size(), b.size()) - 1; k > 0; k--) {
                bool same = a.compare(a.size() - k, k, b, 0, k) == 0;
                if (same) return k;
            }
            return 0;
        };
        vector<vector<int>> ov(n, vector<int>(n, 0));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i != j) ov[i][j] = overlap(words[i], words[j]);
            }
        }

        string best;
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        do {
            string text = words[order[0]];
            for (int i = 1; i < n; i++) {
                int shared = ov[order[i - 1]][order[i]];
                text += words[order[i]].substr(shared);
            }
            if (best.empty() || text.size() < best.size()) best = text;
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
