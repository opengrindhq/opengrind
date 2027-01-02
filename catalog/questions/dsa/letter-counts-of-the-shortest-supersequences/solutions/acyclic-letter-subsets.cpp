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
        vector<bool> good(1 << m, false);
        good[0] = true;
        for (int mask = 1; mask < (1 << m); mask++) {
            if (mask & forced) continue;
            int first = -1, rest = mask;
            for (int v = 0; v < m; v++) {
                if (((mask >> v) & 1) && (into[v] & mask) == 0) {
                    first = v;
                    rest = mask ^ (1 << v);
                    break;
                }
            }
            bool fits = first != -1 && good[rest];
            good[mask] = fits;
        }
        auto bits = [](int x) {
            int count = 0;
            for (; x; x &= x - 1) count++;
            return count;
        };
        int most = 0;
        for (int mask = 0; mask < (1 << m); mask++) {
            if (good[mask]) most = max(most, bits(mask));
        }
        vector<vector<int>> out;
        for (int mask = 0; mask < (1 << m); mask++) {
            if (good[mask] && bits(mask) == most) {
                vector<int> vec(26, 0);
                for (int i = 0; i < m; i++) vec[letters[i]] = ((mask >> i) & 1) ? 1 : 2;
                out.push_back(vec);
            }
        }
        return out;
    }
};
