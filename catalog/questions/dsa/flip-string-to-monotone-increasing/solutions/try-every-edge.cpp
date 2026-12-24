#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minFlipsMonoIncr(string s) {
        int n = (int)s.size();
        int best = n;
        for (int edge = 0; edge <= n; edge++) {
            // Every 1 before the edge flips to 0, and every 0 from the edge on flips to 1.
            int onesBefore = 0;
            int zerosAfter = 0;
            for (int i = 0; i < n; i++) {
                if (i < edge && s[i] == '1') {
                    onesBefore++;
                }
                if (i >= edge && s[i] == '0') {
                    zerosAfter++;
                }
            }
            int cost = onesBefore + zerosAfter;
            best = min(best, cost);
        }
        return best;
    }
};
