#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int numberOfSubstrings(string s, int k) {
        int n = s.size();
        // counts holds the copies of each letter in the window, s[left] up to s[right - 1].
        int counts[26] = {0};
        int right = 0;
        int total = 0;
        for (int left = 0; left < n; left++) {
            int most = *max_element(counts, counts + 26);
            while (right < n && most < k) {
                counts[s[right] - 'a']++;
                right++;
                most = *max_element(counts, counts + 26);
            }
            if (most >= k) {
                // firstEnd is the first end that works, so every end from there on works too.
                int firstEnd = right - 1;
                int ends = n - firstEnd;
                total += ends;
            }
            counts[s[left] - 'a']--;
        }
        return total;
    }
};
