#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestPairSum(vector<int>& arr, int x) {
        vector<int> best;
        int bestGap = INT_MAX;
        int n = (int)arr.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = arr[i] + arr[j];
                int gap = abs(total - x);
                if (gap < bestGap) {
                    bestGap = gap;
                    best = {arr[i], arr[j]};
                }
            }
        }
        return best;
    }
};
