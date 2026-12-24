#include <algorithm>
#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int equalSubstring(string s, string t, int maxCost) {
        int left = 0;
        int total = 0;
        int best = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            int cost = abs(s[right] - t[right]);
            total += cost;
            while (total > maxCost) {
                int dropped = abs(s[left] - t[left]);
                left++;
                total -= dropped;
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
