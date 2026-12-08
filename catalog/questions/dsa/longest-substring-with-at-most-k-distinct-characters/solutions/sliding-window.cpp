#include <algorithm>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int longestSubstringAtMostK(string s, int k) {
        unordered_map<char, int> counts;
        int left = 0, best = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            counts[s[right]]++;
            while ((int)counts.size() > k) {
                if (--counts[s[left]] == 0) counts.erase(s[left]);
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
