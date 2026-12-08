#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumLengthSubstring(string s) {
        vector<int> counts(26, 0);
        int left = 0, best = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            counts[s[right] - 'a']++;
            while (counts[s[right] - 'a'] > 2) {
                counts[s[left] - 'a']--;
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
