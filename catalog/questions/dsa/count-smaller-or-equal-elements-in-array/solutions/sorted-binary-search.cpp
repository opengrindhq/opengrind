#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSmallerOrEqual(vector<int>& a, vector<int>& b) {
        vector<int> sortedB(b);
        sort(sortedB.begin(), sortedB.end());
        vector<int> result;
        for (int x : a) {
            // The count for x is always between lo and hi.
            int lo = 0, hi = (int)sortedB.size();
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int value = sortedB[mid];
                if (value <= x) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            int count = lo;
            result.push_back(count);
        }
        return result;
    }
};
