#include <string>
#include <vector>
#include <algorithm>
#include <utility>
using namespace std;

class Solution {
public:
    string longestDupSubstring(string s) {
        int n = s.size();
        // Sort the starting positions by the suffix that begins there. Each round ranks twice as many letters.
        vector<int> rank(n), order(n);
        for (int i = 0; i < n; i++) {
            order[i] = i;
            rank[i] = (unsigned char)s[i];
        }
        for (int step = 1;; step *= 2) {
            vector<int> front = rank, back(n), fresh(n, 0);
            for (int i = 0; i < n; i++) back[i] = i + step < n ? rank[i + step] : -1;
            auto before = [&](int a, int b) {
                return make_pair(front[a], back[a]) < make_pair(front[b], back[b]);
            };
            sort(order.begin(), order.end(), before);
            for (int idx = 1; idx < n; idx++) {
                int a = order[idx - 1], b = order[idx];
                fresh[b] = fresh[a] + (before(a, b) ? 1 : 0);
            }
            rank = fresh;
            if (rank[order[n - 1]] == n - 1) break;
        }

        // Measure how many letters each suffix shares with the one just above it (Kasai's method).
        vector<int> where(n), shared(n, 0);
        for (int idx = 0; idx < n; idx++) where[order[idx]] = idx;
        int h = 0;
        for (int i = 0; i < n; i++) {
            int place = where[i];
            if (place > 0) {
                int j = order[place - 1];
                while (i + h < n && j + h < n && s[i + h] == s[j + h]) h++;
                shared[place] = h;
                if (h > 0) h--;
            } else {
                h = 0;
            }
        }

        int best = 0, at = 0;
        for (int idx = 1; idx < n; idx++) {
            int length = shared[idx];
            if (length > best) {
                best = length;
                at = order[idx];
            }
        }
        return s.substr(at, best);
    }
};
