#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(string s) {
        int n = s.size();
        // z[i]: how many letters, reading on from position i, agree with the front of s.
        vector<int> z(n, 0);
        if (n > 0) z[0] = n;
        int left = 0, right = 0;  // the box: the match found so far that reaches furthest right
        for (int i = 1; i < n; i++) {
            int known = 0;
            if (i < right) {
                int twin = i - left;   // the same place in the front of s
                int room = right - i;  // letters left in the box
                known = min(room, z[twin]);
            }
            z[i] = known;
            while (i + z[i] < n && s[z[i]] == s[i + z[i]]) z[i]++;
            if (i + z[i] > right) {
                left = i;
                right = i + z[i];
            }
        }
        vector<int> best(n + 1, 0);  // best[k]: the fewest moves that build the first k letters
        for (int length = 1; length <= n; length++) {
            int appended = best[length - 1] + 1;
            best[length] = appended;
            int half = length / 2;
            int extra = length % 2;  // 1 when the length is odd
            if (extra == 0 && z[half] >= half) {
                int doubled = best[half] + 1;
                best[length] = min(appended, doubled);
            }
        }
        return best[n];
    }
};
