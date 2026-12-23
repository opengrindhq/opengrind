#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findLengthOfShortestSubarray(vector<int>& arr) {
        int n = arr.size();
        int best = n;  // removing everything always works
        for (int left = 0; left <= n; left++) {
            int shortest = n;  // the shortest block starting at left that works
            for (int right = left; right <= n; right++) {
                // Cut out arr[left..right-1] and check what is left.
                vector<int> rest(arr.begin(), arr.begin() + left);
                rest.insert(rest.end(), arr.begin() + right, arr.end());
                if (is_sorted(rest.begin(), rest.end())) {
                    shortest = min(shortest, right - left);
                }
            }
            best = min(best, shortest);
        }
        return best;
    }
};
