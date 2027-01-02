#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long maxSum(vector<int>& arr1, vector<int>& arr2) {
        // best[c]: the best score so far when the last index is kept (c = 0) or swapped (c = 1).
        int n = arr1.size();
        long first = abs(arr1[0] - arr2[0]);
        vector<long> best = {first, first};
        for (int i = 1; i < n; i++) {
            long kept = best[0];
            long swapped = best[1];
            int bottomKept = arr2[i - 1];
            int bottomSwapped = arr1[i - 1];
            long gap = abs(arr1[i] - arr2[i]);
            vector<long> nextBest(2, 0);
            for (int choice = 0; choice < 2; choice++) {
                int top = choice == 0 ? arr1[i] : arr2[i];
                long linkKept = abs(top - bottomKept);
                long linkSwapped = abs(top - bottomSwapped);
                long fromKept = kept + linkKept;
                long fromSwapped = swapped + linkSwapped;
                long total = max(fromKept, fromSwapped) + gap;
                nextBest[choice] = total;
            }
            best = nextBest;
        }
        long result = max(best[0], best[1]);
        return result;
    }
};
