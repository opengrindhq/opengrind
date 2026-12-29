#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPartitionsAfterOperations(string s, int k) {
        int n = s.size();
        // nxt[i][c]: first index >= i holding letter c, or n when there is none
        vector<vector<int>> nxt(n + 1, vector<int>(26, n));
        for (int i = n - 1; i >= 0; i--) {
            nxt[i] = nxt[i + 1];
            nxt[i][s[i] - 'a'] = i;
        }
        // fresh[start]: pieces in s[start..] when a piece starts there and nothing changes
        vector<int> fresh(n + 1, 0);
        for (int start = n - 1; start >= 0; start--) {
            vector<int> row = nxt[start];
            sort(row.begin(), row.end());
            int cut = k < 26 ? row[k] : n;
            fresh[start] = 1 + fresh[cut];
        }
        int best = fresh[0];
        // The open piece just before position p: its letters, how many there are, and the pieces done before it.
        int mask = 0, size = 0, done = 0;
        for (int p = 0; p < n; p++) {
            const vector<int>& ahead = nxt[p + 1];
            vector<int> absent;
            for (int c = 0; c < 26; c++)
                if (!(mask >> c & 1)) absent.push_back(ahead[c]);
            sort(absent.begin(), absent.end());
            absent.push_back(n);
            int late = absent[k - size];  // the cut when the changed letter takes no extra place
            int early, later, before;
            if (size < k) {
                // A new letter takes one place, so the cut comes one new letter sooner.
                early = absent[k - size - 1];
                later = late;
                before = done;
            } else {
                // No place is left: a letter the open piece lacks starts the next piece at p.
                vector<int> nearest = ahead;
                sort(nearest.begin(), nearest.end());
                nearest.push_back(n);
                early = nearest[k - 1];
                later = nearest[k];
                before = done + 1;
            }
            int joins = done + 1 + fresh[late];
            int splits = before + 1 + fresh[early];
            int slower = before + 1 + fresh[later];
            for (int x = 0; x < 26; x++) {
                // x is held already, or is new up to the cut, or comes again before it.
                int total = (mask >> x & 1) ? joins : early < ahead[x] ? splits : slower;
                best = max(best, total);
            }
            int c = s[p] - 'a';
            if (mask >> c & 1) continue;
            if (size == k) {
                done++;
                mask = 0;
                size = 0;
            }
            mask |= 1 << c;
            size++;
        }
        return best;
    }
};
