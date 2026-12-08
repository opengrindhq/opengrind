#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int reversePairs(vector<int>& nums) {
        int n = nums.size();
        vector<long long> a(nums.begin(), nums.end());
        vector<long long> buf(n);
        long long count = 0;
        for (int width = 1; width < n; width *= 2) {
            for (int lo = 0; lo + width < n; lo += 2 * width) {
                int mid = lo + width;
                int hi = min(lo + 2 * width, n);
                // Both halves are sorted: count the qualifying right numbers for each left number.
                int j = mid;
                for (int i = lo; i < mid; i++) {
                    while (j < hi && a[i] > 2 * a[j]) j++;
                    count += j - mid;
                }
                // Merge the two sorted halves.
                int p = lo, q = mid, k = lo;
                while (p < mid && q < hi) {
                    buf[k++] = a[p] <= a[q] ? a[p++] : a[q++];
                }
                while (p < mid) buf[k++] = a[p++];
                while (q < hi) buf[k++] = a[q++];
                for (int t = lo; t < hi; t++) a[t] = buf[t];
            }
        }
        return (int)count;
    }
};
