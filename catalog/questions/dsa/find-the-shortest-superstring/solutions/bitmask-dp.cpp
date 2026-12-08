#include <algorithm>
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
                if (a.compare(a.size() - k, k, b, 0, k) == 0) return k;
            }
            return 0;
        };
        vector<vector<int>> ov(n, vector<int>(n, 0));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i != j) ov[i][j] = overlap(words[i], words[j]);
            }
        }

        const int INF = 1000000000;
        int full = (1 << n) - 1;
        // cost[mask][last]: the shortest glued length of the words in mask, ending with word `last`.
        vector<vector<int>> cost(1 << n, vector<int>(n, INF));
        vector<vector<int>> prev(1 << n, vector<int>(n, -1));
        for (int i = 0; i < n; i++) cost[1 << i][i] = words[i].size();
        for (int mask = 1; mask <= full; mask++) {
            for (int last = 0; last < n; last++) {
                if (!((mask >> last) & 1) || cost[mask][last] == INF) continue;
                for (int nxt = 0; nxt < n; nxt++) {
                    if ((mask >> nxt) & 1) continue;
                    int newMask = mask | (1 << nxt);
                    int c = cost[mask][last] + (int)words[nxt].size() - ov[last][nxt];
                    if (c < cost[newMask][nxt]) {
                        cost[newMask][nxt] = c;
                        prev[newMask][nxt] = last;
                    }
                }
            }
        }

        // Walk back from the best last word to get the order, then glue the words in that order.
        int last = 0;
        for (int j = 1; j < n; j++) {
            if (cost[full][j] < cost[full][last]) last = j;
        }
        vector<int> order;
        int mask = full;
        while (last != -1) {
            order.push_back(last);
            int before = prev[mask][last];
            mask ^= 1 << last;
            last = before;
        }
        reverse(order.begin(), order.end());

        string text = words[order[0]];
        for (size_t i = 1; i < order.size(); i++) {
            int a = order[i - 1], b = order[i];
            text += words[b].substr(ov[a][b]);
        }
        return text;
    }
};
