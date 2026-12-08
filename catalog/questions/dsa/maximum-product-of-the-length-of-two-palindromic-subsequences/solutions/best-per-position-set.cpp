#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(string s) {
        int n = s.size();
        int full = (1 << n) - 1;
        // best[mask]: the longest palindrome made only from the positions in mask.
        vector<int> best(1 << n, 0);
        for (int mask = 0; mask <= full; mask++) {
            string chars;
            for (int i = 0; i < n; i++)
                if ((mask >> i) & 1) chars += s[i];
            string reversed(chars.rbegin(), chars.rend());
            if (chars == reversed) best[mask] = chars.size();
        }
        // Pass each value on to every larger set that contains it.
        for (int i = 0; i < n; i++)
            for (int mask = 0; mask <= full; mask++)
                if ((mask >> i) & 1)
                    best[mask] = max(best[mask], best[mask ^ (1 << i)]);
        int answer = 0;
        for (int mask = 0; mask <= full; mask++)
            answer = max(answer, best[mask] * best[full ^ mask]);
        return answer;
    }
};
