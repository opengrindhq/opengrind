#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNearestSmallerDiff(vector<int>& arr) {
        int n = arr.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            int value = arr[i];
            int l = i - 1;
            while (l >= 0 && arr[l] >= value) l--;
            int leftValue = l >= 0 ? arr[l] : 0;
            int r = i + 1;
            while (r < n && arr[r] >= value) r++;
            int rightValue = r < n ? arr[r] : 0;
            int difference = abs(leftValue - rightValue);
            best = max(best, difference);
        }
        return best;
    }
};
