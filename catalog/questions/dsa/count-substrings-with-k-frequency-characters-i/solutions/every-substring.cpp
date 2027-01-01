#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int numberOfSubstrings(string s, int k) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int found = 0;
            for (int end = start; end < n; end++) {
                // Count the letters of s[start..end] from scratch.
                int counts[26] = {0};
                for (int i = start; i <= end; i++) {
                    counts[s[i] - 'a']++;
                }
                if (*max_element(counts, counts + 26) >= k) {
                    found++;
                }
            }
            total += found;
        }
        return total;
    }
};
