#include <algorithm>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int longestExactDistinct(string s, int k) {
        unordered_map<char, int> counts;
        int left = 0, best = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            char ch = s[right];
            counts[ch]++;
            while ((int)counts.size() > k) {
                char out = s[left];
                if (--counts[out] == 0) counts.erase(out);
                left++;
            }
            int length = right - left + 1;
            if ((int)counts.size() == k) best = max(best, length);
        }
        return best;
    }
};
