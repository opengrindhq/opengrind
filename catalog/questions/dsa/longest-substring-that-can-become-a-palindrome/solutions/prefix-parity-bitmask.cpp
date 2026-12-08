#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindromeLength(string s) {
        vector<int> firstSeen(1024, -1);
        firstSeen[0] = 0;
        int mask = 0, best = 0;
        for (int end = 1; end <= (int)s.size(); end++) {
            mask ^= 1 << (s[end - 1] - '0');
            for (int flip = -1; flip < 10; flip++) {
                int candidate = flip < 0 ? mask : mask ^ (1 << flip);
                if (firstSeen[candidate] >= 0) best = max(best, end - firstSeen[candidate]);
            }
            if (firstSeen[mask] < 0) firstSeen[mask] = end;
        }
        return best;
    }
};
