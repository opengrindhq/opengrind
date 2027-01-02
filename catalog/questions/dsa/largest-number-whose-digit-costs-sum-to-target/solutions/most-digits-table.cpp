#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestNumber(vector<int>& cost, int target) {
        vector<int> most(target + 1, -1);
        most[0] = 0;
        for (int t = 1; t <= target; t++) {
            int best = -1;
            for (int d = 1; d <= 9; d++) {
                int c = cost[d - 1];
                if (c <= t && most[t - c] >= 0) best = max(best, most[t - c] + 1);
            }
            most[t] = best;
        }
        if (most[target] < 0) return "0";
        string out;
        int left = target;
        while (left > 0) {
            for (int d = 9; d >= 1; d--) {
                int c = cost[d - 1];
                if (c <= left && most[left - c] >= 0 && most[left - c] == most[left] - 1) {
                    out += char('0' + d);
                    left -= c;
                    break;
                }
            }
        }
        return out;
    }
};
