#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestDistancePair(vector<int>& nums, int k) {
        vector<int> a = nums;
        sort(a.begin(), a.end());
        int lo = 0, hi = a.back() - a.front();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            long long pairs = 0;
            int left = 0;
            for (int right = 0; right < (int)a.size(); right++) {
                while (a[right] - a[left] > mid) left++;
                int partners = right - left;
                pairs += partners;
            }
            if (pairs >= k) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
