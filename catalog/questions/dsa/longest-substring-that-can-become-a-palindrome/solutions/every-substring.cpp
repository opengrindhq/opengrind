#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindromeLength(string s) {
        int best = 0;
        int n = (int)s.size();
        for (int start = 0; start < n; start++) {
            vector<int> parity(10, 0);  // 1 for each digit whose count in the substring is odd
            int odd = 0;                // how many digits have an odd count
            for (int end = start; end < n; end++) {
                int d = s[end] - '0';
                parity[d] ^= 1;
                odd += parity[d] ? 1 : -1;
                int length = end - start + 1;
                if (odd <= 1) best = max(best, length);
            }
        }
        return best;
    }
};
