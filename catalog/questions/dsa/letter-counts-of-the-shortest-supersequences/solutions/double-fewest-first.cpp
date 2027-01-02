#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> shortestSupersequenceCounts(vector<string>& words) {
        vector<bool> present(26, false);
        for (const string& w : words) {
            for (char c : w) present[c - 'a'] = true;
        }
        vector<int> index(26, -1), letters;
        for (int c = 0; c < 26; c++) {
            if (present[c]) {
                index[c] = letters.size();
                letters.push_back(c);
            }
        }
        int m = letters.size();
        vector<int> into(m, 0);
        int forced = 0;
        for (const string& w : words) {
            int a = index[w[0] - 'a'], b = index[w[1] - 'a'];
            if (a == b) {
                forced |= 1 << a;
            } else {
                into[b] |= 1 << a;
            }
        }
        auto bits = [](int x) {
            int count = 0;
            for (; x; x &= x - 1) count++;
            return count;
        };
        vector<vector<int>> out;
        // size: how many letters appear once. Start with as many as possible, so few are doubled.
        for (int size = m; size >= 0 && out.empty(); size--) {
            for (int once = 0; once < (1 << m); once++) {
                if ((once & forced) != 0 || bits(once) != size) continue;
                // Place the letters of once in order: each must have no arrow from one still left.
                int left = once;
                while (left != 0) {
                    int first = -1;
                    for (int v = 0; v < m; v++) {
                        if (((left >> v) & 1) != 0 && (into[v] & left) == 0) {
                            first = v;
                            break;
                        }
                    }
                    if (first == -1) break;
                    left ^= 1 << first;
                }
                if (left == 0) {
                    vector<int> vec(26, 0);
                    for (int i = 0; i < m; i++) vec[letters[i]] = ((once >> i) & 1) != 0 ? 1 : 2;
                    out.push_back(vec);
                }
            }
        }
        return out;
    }
};
