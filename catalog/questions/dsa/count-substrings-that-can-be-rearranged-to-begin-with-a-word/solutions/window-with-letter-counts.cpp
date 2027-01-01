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
                int entering = word1[right] - 'a';
                if (have[entering] < need[entering]) missing--;
                have[entering]++;
                right++;
            }
            if (missing == 0) {
                int first = right - 1;  // the first end that works from left; every later end works too
                int works = n - first;
                total += works;
            }
            int leaving = word1[left] - 'a';
            have[leaving]--;
            if (have[leaving] < need[leaving]) missing++;
        }
        return total;
    }
};
