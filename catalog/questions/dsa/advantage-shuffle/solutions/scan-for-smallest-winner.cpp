#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> advantageCount(vector<int>& nums1, vector<int>& nums2) {
        int n = nums2.size();
        vector<int> remaining = nums1;
        sort(remaining.begin(), remaining.end());
        // Positions from the weakest opponent up.
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int x, int y) { return nums2[x] < nums2[y]; });
        vector<int> answer(n, 0);
        for (int i : order) {
            // When no number left can win, the smallest is spent.
            int beat = 0;
            for (int j = 0; j < (int)remaining.size(); j++) {
                if (remaining[j] > nums2[i]) {
                    beat = j;
                    break;
                }
            }
            answer[i] = remaining[beat];
            remaining.erase(remaining.begin() + beat);
        }
        return answer;
    }
};
