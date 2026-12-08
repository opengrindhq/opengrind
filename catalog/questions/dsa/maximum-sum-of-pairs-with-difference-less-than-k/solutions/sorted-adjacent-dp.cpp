#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxClosePairSum(vector<int>& arr, int k) {
        vector<int> s(arr);
        sort(s.begin(), s.end());
        int n = s.size();
        vector<int> best(n + 1, 0);
        for (int i = 1; i <= n; i++) {
            best[i] = best[i - 1];
            if (i >= 2 && s[i - 1] - s[i - 2] < k) {
                best[i] = max(best[i], best[i - 2] + s[i - 1] + s[i - 2]);
            }
        }
        return best[n];
    }
};
