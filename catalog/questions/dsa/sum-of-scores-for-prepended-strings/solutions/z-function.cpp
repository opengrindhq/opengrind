#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long sumScores(string s) {
        int n = s.size();
        vector<int> z(n, 0);
        z[0] = n;  // the whole string matches itself
        long long total = n;
        int left = 0, right = 0;  // the box: the match found so far that reaches furthest right
        for (int i = 1; i < n; i++) {
            int known = 0;
            if (i < right) {
                int twin = i - left;  // the same place in the front of s
                int room = right - i;  // letters left in the box
                known = min(room, z[twin]);
            }
            z[i] = known;
            while (i + z[i] < n && s[z[i]] == s[i + z[i]]) {
                z[i]++;
            }
            if (i + z[i] > right) {
                left = i;
                right = i + z[i];
            }
            total += z[i];
        }
        return total;
    }
};
