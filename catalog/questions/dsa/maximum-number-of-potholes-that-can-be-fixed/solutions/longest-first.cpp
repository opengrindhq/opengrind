#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPotholesFixed(string road, int budget) {
        vector<int> runs;
        int cur = 0;
        for (char c : road) {
            if (c == 'x') {
                cur++;
            } else {
                if (cur > 0) runs.push_back(cur);
                cur = 0;
            }
        }
        if (cur > 0) runs.push_back(cur);
        sort(runs.rbegin(), runs.rend());
        int total = 0, left = budget;
        for (int length : runs) {
            if (left >= length + 1) {
                total += length;
                left -= length + 1;
            } else {
                if (left >= 2) total += left - 1;
                break;
            }
        }
        return total;
    }
};
