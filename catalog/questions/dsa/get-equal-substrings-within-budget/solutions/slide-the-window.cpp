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
            total += abs(s[right] - t[right]);
            while (total > maxCost) {
                total -= abs(s[left] - t[left]);
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
