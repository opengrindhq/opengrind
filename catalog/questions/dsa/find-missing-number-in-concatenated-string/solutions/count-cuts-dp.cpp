#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findMissing(string s) {
        int n = s.size();
        // State index: end position p, piece length L, skips k.
        auto at = [](int p, int L, int k) { return (p * 7 + L) * 2 + k; };
        auto ok = [&](int i, int j) { return j - i == 1 || s[i] != '0'; };
        vector<int> cnt((n + 1) * 14, 0);
        vector<int> val((n + 1) * 14, 0);
        for (int L = 1; L <= 6; L++) cnt[at(n, L, 1)] = 1;
        for (int p = n - 1; p >= 1; p--) {
            for (int L = 1; L <= min(6, p); L++) {
                if (!ok(p - L, p)) continue;
                int v = stoi(s.substr(p - L, L));
                for (int k = 0; k < 2; k++) {
                    int count = 0, skipped = 0;
                    for (int M = 1; M <= 6; M++) {
                        if (p + M > n || !ok(p, p + M)) continue;
                        int w = stoi(s.substr(p, M));
                        if (w == v + 1) {
                            int c = cnt[at(p + M, M, k)];
                            if (c) { count += c; skipped = val[at(p + M, M, k)]; }
                        } else if (w == v + 2 && k == 0) {
                            int c = cnt[at(p + M, M, 1)];
                            if (c) { count += c; skipped = v + 1; }
                        }
                    }
                    cnt[at(p, L, k)] = min(count, 2);
                    val[at(p, L, k)] = skipped;
                }
            }
        }
        int total = 0, answer = 0;
        for (int L = 1; L <= min(6, n); L++) {
            if (!ok(0, L)) continue;
            int c = cnt[at(L, L, 0)];
            if (c) { total += c; answer = val[at(L, L, 0)]; }
        }
        return total == 1 ? answer : -1;
    }
};
