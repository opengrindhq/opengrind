#include <vector>
using namespace std;

class Solution {
public:
    int numOfSubarrays(vector<int>& arr, int k, int threshold) {
        // A run's average is at least threshold exactly when its sum is at least k * threshold.
        long long target = (long long)k * threshold;
        long long window = 0;
        for (int i = 0; i < k; i++) {
            window += arr[i];
        }
        int count = window >= target ? 1 : 0;
        for (int i = k; i < (int)arr.size(); i++) {
            // The run moves one place right: arr[i - k] leaves on the left, arr[i] arrives on the right.
            window += arr[i] - arr[i - k];
            if (window >= target) {
                count++;
            }
        }
        return count;
    }
};
