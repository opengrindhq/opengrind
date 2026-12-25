#include <vector>
using namespace std;

class Solution {
public:
    int numOfSubarrays(vector<int>& arr, int k, int threshold) {
        // A run's average is at least threshold exactly when its sum is at least k * threshold.
        long long target = (long long)k * threshold;
        int count = 0;
        for (int start = 0; start + k <= (int)arr.size(); start++) {
            long long total = 0;  // every number of this run, from scratch
            for (int j = start; j < start + k; j++) total += arr[j];
            if (total >= target) count++;
        }
        return count;
    }
};
