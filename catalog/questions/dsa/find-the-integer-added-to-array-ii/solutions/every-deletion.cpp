#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumAddedInteger(vector<int>& nums1, vector<int>& nums2) {
        vector<int> a = nums1, b = nums2;
        sort(a.begin(), a.end());
        sort(b.begin(), b.end());
        int n = a.size();
        int best = INT_MAX;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                // Delete positions i and j. The smallest value left must land on the smallest of nums2.
                vector<int> kept;
                for (int k = 0; k < n; k++) {
                    if (k != i && k != j) kept.push_back(a[k]);
                }
                int x = b[0] - kept[0];
                vector<int> moved;
                for (int v : kept) moved.push_back(v + x);
                if (moved == b) best = min(best, x);
            }
        }
        return best;
    }
};
