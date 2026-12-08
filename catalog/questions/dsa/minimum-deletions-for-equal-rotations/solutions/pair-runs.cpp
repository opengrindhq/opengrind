#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minDeletions(string s) {
        int n = s.size();
        int best = 0;
        int count[10] = {0};
        for (char c : s) count[c - '0']++;
        for (int d = 0; d < 10; d++) best = max(best, count[d]);
        for (int x = 0; x < 10; x++)
            for (int y = x + 1; y < 10; y++) {
                int runs = 0;
                char last = 0;
                for (char c : s) {
                    int d = c - '0';
                    if ((d == x || d == y) && c != last) {
                        runs++;
                        last = c;
                    }
                }
                best = max(best, runs - runs % 2);
            }
        return n - best;
    }
};
