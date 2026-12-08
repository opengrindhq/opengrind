#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPartitionsAfterOperations(string s, int k) {
        int n = s.size();
        vector<vector<int>> nxt(n + 1, vector<int>(26, n));
        for (int i = n - 1; i >= 0; i--) {
            nxt[i] = nxt[i + 1];
            nxt[i][s[i] - 'a'] = i;
        }
        vector<int> fresh(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            vector<int> vals = nxt[i];
            sort(vals.begin(), vals.end());
            int cut = k < 26 ? vals[k] : n;
            fresh[i] = cut < n ? 1 + fresh[cut] : 1;
        }
        int best = fresh[0];
        int mask = 0, size = 0, cnt = 0;
        for (int p = 0; p < n; p++) {
            const vector<int>& row = nxt[p + 1];
            vector<int> vals;
            for (int c = 0; c < 26; c++)
                if (!(mask >> c & 1)) vals.push_back(row[c]);
            sort(vals.begin(), vals.end());
            int m = k - size;
            int a = m == 0 ? p : (m - 1 < (int)vals.size() ? vals[m - 1] : n);
            int f = m < (int)vals.size() ? vals[m] : n;
            for (int x = 0; x < 26; x++) {
                int e;
                if (mask >> x & 1) e = f;
                else if (a < n && a < row[x]) e = a;
                else e = f;
                int total;
                if (e == p) {
                    vector<int> others;
                    for (int c = 0; c < 26; c++)
                        if (c != x) others.push_back(row[c]);
                    sort(others.begin(), others.end());
                    int e2 = k - 1 < (int)others.size() ? others[k - 1] : n;
                    total = cnt + 2 + (e2 < n ? fresh[e2] : 0);
                } else if (e < n) {
                    total = cnt + 1 + fresh[e];
                } else {
                    total = cnt + 1;
                }
                best = max(best, total);
            }
            int c = s[p] - 'a';
            if (mask >> c & 1) {
                // letter already in the open piece
            } else if (size == k) {
                cnt++;
                mask = 1 << c;
                size = 1;
            } else {
                mask |= 1 << c;
                size++;
            }
        }
        return best;
    }
};
