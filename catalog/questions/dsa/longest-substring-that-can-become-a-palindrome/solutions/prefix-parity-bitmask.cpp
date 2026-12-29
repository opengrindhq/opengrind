#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindromeLength(string s) {
        vector<int> firstSeen(1024, -1);  // after how many digits each set of odd digits first came up
        firstSeen[0] = 0;
        int mask = 0;  // one bit per digit: 1 when its count so far is odd
        int best = 0;
        for (int end = 1; end <= (int)s.size(); end++) {
            mask ^= 1 << (s[end - 1] - '0');
            int start = end;
            for (int flip = -1; flip < 10; flip++) {
                int candidate = flip < 0 ? mask : mask ^ (1 << flip);
                if (firstSeen[candidate] >= 0) start = min(start, firstSeen[candidate]);
            }
            int length = end - start;
            best = max(best, length);
            if (firstSeen[mask] < 0) firstSeen[mask] = end;
        }
        return best;
    }
};
