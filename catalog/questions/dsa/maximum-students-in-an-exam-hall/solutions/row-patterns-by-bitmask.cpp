#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxStudents(vector<vector<char>>& seats) {
        int m = seats.size(), n = seats[0].size();
        int full = 1 << n;
        vector<int> good(m, 0);
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (seats[r][c] == '.') good[r] |= 1 << c;
            }
        }
        // A row pattern has one bit for each student. It is usable only when no two students sit side by side:
        // move everyone one seat to the left, and nobody lands on a student.
        vector<int> patterns;
        for (int mask = 0; mask < full; mask++) {
            int moved = mask >> 1;
            int clash = mask & moved;
            if (clash == 0) patterns.push_back(mask);
        }
        // best[p] is the most students seated so far when the last row uses pattern p; -1 means unreachable.
        vector<int> best(full, -1);
        best[0] = 0;
        for (int r = 0; r < m; r++) {
            vector<int> nxt(full, -1);
            for (int cur : patterns) {
                int needsBroken = cur & ~good[r];
                if (needsBroken) continue;
                int count = __builtin_popcount(cur);
                // The seats that must stay empty in the row in front: one to each side of every student.
                int blocked = (cur << 1) | (cur >> 1);
                vector<int> allowed;
                for (int prev : patterns) {
                    if (best[prev] >= 0 && (prev & blocked) == 0) allowed.push_back(prev);
                }
                int ahead = 0;
                for (int prev : allowed) ahead = max(ahead, best[prev]);
                nxt[cur] = ahead + count;
            }
            best = nxt;
        }
        return *max_element(best.begin(), best.end());
    }
};
