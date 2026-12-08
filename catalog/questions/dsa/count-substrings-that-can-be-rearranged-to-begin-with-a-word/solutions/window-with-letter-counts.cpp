#include <string>
using namespace std;

class Solution {
public:
    long long validSubstringCount(string word1, string word2) {
        int need[26] = {0}, have[26] = {0};
        for (char ch : word2) need[ch - 'a']++;
        int missing = word2.size();
        int n = word1.size();
        long long total = 0;
        int right = 0;
        for (int left = 0; left < n; left++) {
            while (right < n && missing > 0) {
                int c = word1[right] - 'a';
                if (have[c] < need[c]) missing--;
                have[c]++;
                right++;
            }
            if (missing == 0) total += n - right + 1;
            int c = word1[left] - 'a';
            have[c]--;
            if (have[c] < need[c]) missing++;
        }
        return total;
    }
};
