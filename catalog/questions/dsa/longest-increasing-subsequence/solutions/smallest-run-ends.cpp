#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLis(vector<int>& nums) {
        // ends[k] is the smallest value that can end a rising run of length k + 1.
        vector<int> ends;
        for (int x : nums) {
            // Binary search for the first end that is not smaller than x.
            int lo = 0, hi = (int)ends.size();
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (ends[mid] < x) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            if (lo == (int)ends.size()) {
                ends.push_back(x);
            } else {
                ends[lo] = x;
            }
        }
        return (int)ends.size();
    }
};
