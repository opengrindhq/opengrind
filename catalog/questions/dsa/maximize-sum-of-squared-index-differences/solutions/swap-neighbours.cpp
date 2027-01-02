#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSquaredIndexSum(vector<int>& x) {
        vector<int> order(x);
        int n = order.size();
        long long total = 0;
        for (int i = 0; i < n; i++) {
            long long gap = order[i] - i;
            total += gap * gap;
        }
        int right = 1;
        while (right < n) {
            int left = right - 1;
            int first = order[left];
            int second = order[right];
            int diff = second - first;
            if (diff > 0) {  // the larger value sits later: swap the two
                order[left] = second;
                order[right] = first;
                total += 2 * diff;
                right = max(left, 1);  // the pair before may now be wrong
            } else {
                right++;
            }
        }
        return total;
    }
};
