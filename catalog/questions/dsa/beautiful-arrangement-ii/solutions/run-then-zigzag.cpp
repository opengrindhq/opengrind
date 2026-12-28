#include <vector>
using namespace std;

class Solution {
public:
    vector<int> constructArray(int n, int k) {
        vector<int> ans;
        // The numbers below the block climb in order. Their gaps are all 1, which the block gives anyway.
        for (int v = 1; v < n - k; v++) {
            ans.push_back(v);
        }
        // The last k + 1 numbers alternate between the lowest and highest left, so their gaps are k down to 1.
        int lo = n - k, hi = n, remaining = k + 1;
        bool takeLow = true;
        while (remaining > 0) {
            if (takeLow) {
                ans.push_back(lo);
                lo++;
            } else {
                ans.push_back(hi);
                hi--;
            }
            remaining--;
            takeLow = !takeLow;
        }
        return ans;
    }
};
