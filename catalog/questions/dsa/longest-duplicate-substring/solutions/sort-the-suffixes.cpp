#include <string>
#include <vector>
#include <algorithm>
#include <utility>
using namespace std;

class Solution {
public:
    string longestDupSubstring(string s) {
        int n = s.size();
        vector<int> rank(n), order(n), fresh(n);
        for (int i = 0; i < n; i++) {
            order[i] = i;
            rank[i] = (unsigned char)s[i];
        }
        for (int step = 1;; step *= 2) {
            auto key = [&](int i) {
                return make_pair(rank[i], i + step < n ? rank[i + step] : -1);
            };
            sort(order.begin(), order.end(), [&](int a, int b) { return key(a) < key(b); });
            fresh[order[0]] = 0;
            for (int idx = 1; idx < n; idx++)
                fresh[order[idx]] = fresh[order[idx - 1]] + (key(order[idx - 1]) < key(order[idx]) ? 1 : 0);
            rank = fresh;
            if (rank[order[n - 1]] == n - 1) break;
        }

        vector<int> where(n), shared(n, 0);
        for (int idx = 0; idx < n; idx++) where[order[idx]] = idx;
        int h = 0;
        for (int i = 0; i < n; i++) {
            if (where[i] > 0) {
                int j = order[where[i] - 1];
                while (i + h < n && j + h < n && s[i + h] == s[j + h]) h++;
                shared[where[i]] = h;
                if (h > 0) h--;
            } else {
                h = 0;
            }
        }

        int best = 0, at = 0;
        for (int idx = 1; idx < n; idx++) {
            if (shared[idx] > best) {
                best = shared[idx];
                at = order[idx];
            }
        }
        return s.substr(at, best);
    }
};
