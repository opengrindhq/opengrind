#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSpan(vector<int>& a1, vector<int>& a2) {
        int best = 0;
        int n = a1.size();
        for (int start = 0; start < n; start++) {
            int sum1 = 0, sum2 = 0;
            for (int end = start; end < n; end++) {
                sum1 += a1[end];
                sum2 += a2[end];
                if (sum1 == sum2) {
                    int length = end - start + 1;
                    best = max(best, length);
                }
            }
        }
        return best;
    }
};
