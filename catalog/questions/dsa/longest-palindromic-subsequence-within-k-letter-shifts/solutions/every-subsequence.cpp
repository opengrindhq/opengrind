#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindromicSubsequence(string s, int k) {
        int n = (int)s.size();
        int best = 0;
        // Each bit of mask says whether that letter of s is kept. At least one letter always is.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            vector<int> picked;
            string kept;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    picked.push_back(i);
                    kept += s[i];
                }
            }
            int length = (int)kept.size();
            int cost = 0;
            int left = 0, right = length - 1;
            // Pair the kept letters from the outside in, and add up what each pair costs to match.
            while (left < right) {
                int gap = abs(kept[left] - kept[right]);
                cost += min(gap, 26 - gap);
                left++;
                right--;
            }
            if (cost <= k && length > best) {
                best = length;
            }
        }
        return best;
    }
};
