#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualShare(vector<int>& boxes, int k) {
        long long best = -1;  // the largest total that divides evenly
        int n = (int)boxes.size();
        for (int start = 0; start < n; start++) {
            long long total = 0;
            for (int end = start; end < n; end++) {
                total += boxes[end];
                int leftover = (int)(total % k);
                if (leftover == 0 && total > best) {
                    best = total;
                }
            }
        }
        return best >= 0 ? (int)(best / k) : -1;
    }
};
