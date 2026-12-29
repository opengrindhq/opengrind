#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(string s) {
        int n = s.size();
        vector<int> best(n + 1, 0);  // best[k]: the fewest moves that build the first k letters
        for (int length = 1; length <= n; length++) {
            int appended = best[length - 1] + 1;
            best[length] = appended;
            int half = length / 2;
            int extra = length % 2;  // 1 when the length is odd
            int same = 0;
            if (extra == 0) {
                // Read both halves together, up to the first letter that differs.
                while (same < half && s[same] == s[half + same]) same++;
                if (same == half) {
                    int doubled = best[half] + 1;
                    best[length] = min(appended, doubled);
                }
            }
        }
        return best[n];
    }
};
