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
            char ch = s[right];
            counts[ch]++;
            while (counts.size() > 2) {
                char out = s[left];
                counts[out]--;
                if (counts[out] == 0) counts.erase(out);
                left++;
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
