#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> advantageCount(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        vector<int> ranked = nums1;
        sort(ranked.begin(), ranked.end());
        // Positions from the strongest opponent down.
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int x, int y) { return nums2[x] > nums2[y]; });
        vector<int> answer(n);
        int lo = 0, hi = n - 1;
        for (int i : order) {
            if (ranked[hi] > nums2[i]) {
                answer[i] = ranked[hi--];
            } else {
                // Nothing left can beat this opponent, so spend the weakest number here.
                answer[i] = ranked[lo++];
            }
        }
        return answer;
    }
};
