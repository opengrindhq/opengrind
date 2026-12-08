#include <algorithm>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int longestTwoDistinct(string s) {
        unordered_map<char, int> counts;
        int left = 0;
        int best = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            counts[s[right]]++;
            while (counts.size() > 2) {
                char out = s[left];
                if (--counts[out] == 0) counts.erase(out);
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
