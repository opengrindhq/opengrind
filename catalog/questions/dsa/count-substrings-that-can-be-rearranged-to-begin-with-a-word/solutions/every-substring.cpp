#include <string>
using namespace std;

class Solution {
public:
    long long validSubstringCount(string word1, string word2) {
        int need[26] = {0};
        for (char ch : word2) need[ch - 'a']++;
        int n = word1.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            int have[26] = {0};  // the letters of word1[start..end]
            int missing = word2.size();
            int found = 0;
            for (int end = start; end < n; end++) {
                int ch = word1[end] - 'a';
                if (have[ch] < need[ch]) missing--;
                have[ch]++;
                if (missing == 0) found++;
            }
            total += found;
        }
        return total;
    }
};
