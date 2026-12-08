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
            for (int d = 1; d <= 9; d++) {
                int c = cost[d - 1];
                if (c <= t && most[t - c] >= 0) most[t] = max(most[t], most[t - c] + 1);
            }
        }
        if (most[target] < 0) return "0";
        string out;
        int t = target;
        while (t > 0) {
            for (int d = 9; d >= 1; d--) {
                int c = cost[d - 1];
                if (c <= t && most[t - c] >= 0 && most[t - c] == most[t] - 1) {
                    out += char('0' + d);
                    t -= c;
                    break;
                }
            }
        }
        return out;
    }
};
