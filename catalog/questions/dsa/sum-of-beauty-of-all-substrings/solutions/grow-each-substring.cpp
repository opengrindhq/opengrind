#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int beautySum(string s) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            vector<int> counts(26, 0);
            for (int end = start; end < n; end++) {
                counts[s[end] - 'a']++;
                int hi = 0, lo = INT_MAX;
                for (int c : counts) {
                    if (c > 0) {
                        hi = max(hi, c);
                        lo = min(lo, c);
                    }
                }
                total += hi - lo;
            }
        }
        return total;
    }
};
