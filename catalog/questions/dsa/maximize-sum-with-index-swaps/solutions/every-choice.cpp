#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long maxSum(vector<int>& arr1, vector<int>& arr2) {
        vector<int> swapped(arr1.size(), 0);
        return bestFrom(arr1, arr2, swapped, 0);
    }

private:
    // Best score once indices 0 to i - 1 are decided.
    long bestFrom(const vector<int>& arr1, const vector<int>& arr2, vector<int>& swapped, int i) {
        int n = arr1.size();
        if (i == n) {
            vector<int> top(n), bottom(n);
            long gaps = 0;  // inside each index
            long links = 0;  // from each index to the next
            for (int k = 0; k < n; k++) {
                top[k] = swapped[k] ? arr2[k] : arr1[k];
                bottom[k] = swapped[k] ? arr1[k] : arr2[k];
                gaps += abs(top[k] - bottom[k]);
                if (k > 0) {
                    links += abs(top[k] - bottom[k - 1]);
                }
            }
            long score = gaps + links;
            return score;
        }
        swapped[i] = 0;
        long ifKept = bestFrom(arr1, arr2, swapped, i + 1);
        swapped[i] = 1;
        long ifSwapped = bestFrom(arr1, arr2, swapped, i + 1);
        return max(ifKept, ifSwapped);
    }
};
