#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int fewestBalancedPieces(string s) {
        int n = s.size();
        vector<int> best(n + 1, n);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            int counts[26] = {0};
            int distinct = 0;
            int most = 0;
            for (int end = start; end < n; end++) {
                int letter = s[end] - 'a';
                if (counts[letter] == 0) distinct++;
                counts[letter]++;
                most = max(most, counts[letter]);
                if (distinct * most == end - start + 1) {
                    best[end + 1] = min(best[end + 1], best[start] + 1);
                }
            }
        }
        return best[n];
    }
};
