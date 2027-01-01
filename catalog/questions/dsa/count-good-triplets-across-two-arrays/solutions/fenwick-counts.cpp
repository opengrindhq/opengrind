#include <vector>
using namespace std;

class Solution {
public:
    long long goodTriplets(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        vector<int> pos2(n);
        for (int i = 0; i < n; i++) pos2[nums2[i]] = i;
        vector<int> tree(n + 1, 0);
        long long total = 0;
        for (int i = 0; i < n; i++) {
            int v = nums1[i];
            int p = pos2[v];
            long long left = 0;
            for (int j = p; j > 0; j -= j & -j) left += tree[j];
            int placesAfter = n - 1 - p;
            long long passedAfter = i - left;
            long long right = placesAfter - passedAfter;
            total += left * right;
            for (int j = p + 1; j <= n; j += j & -j) tree[j]++;
        }
        return total;
    }
};
