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
        int best = INT_MAX;
        // Two deletions leave the smallest survivor at one of the first three sorted positions.
        for (int i = 0; i < 3; i++) {
            int x = b[0] - a[i];
            if (x >= best) continue;
            // Both lists are in order, so one pass matches what it can and skips the deleted values.
            size_t j = 0;
            for (size_t k = 0; k < a.size(); k++) {
                int moved = a[k] + x;
                if (j < b.size() && moved == b[j]) j++;
            }
            if (j == b.size()) best = x;
        }
        return best;
    }
};
