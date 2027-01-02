#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxOrSum(vector<int>& arr1, vector<int>& arr2) {
        int n = arr1.size();
        // For each length, the largest OR of a run that long, and the two added.
        vector<int> best1(n + 1), best2(n + 1), score(n + 1);
        for (int start = 0; start < n; start++) {
            int or1 = 0, or2 = 0;
            for (int end = start; end < n; end++) {
                or1 |= arr1[end];  // the OR of arr1 from start to end
                or2 |= arr2[end];
                int length = end - start + 1;
                best1[length] = max(best1[length], or1);
                best2[length] = max(best2[length], or2);
                score[length] = best1[length] + best2[length];
            }
        }
        return *max_element(score.begin(), score.end());
    }
};
