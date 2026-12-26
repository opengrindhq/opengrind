#include <vector>
using namespace std;

class Solution {
public:
    int numOfSubarrays(vector<int>& arr, int k, int threshold) {
        // A run's average is at least threshold exactly when its sum is at least k * threshold.
        long long target = (long long)k * threshold;
        long long first = 0;  // the first run, added up once
        for (int i = 0; i < k; i++) {
            first += arr[i];
        }
        long long window = first;
        int count = window >= target ? 1 : 0;
        for (int i = k; i < (int)arr.size(); i++) {
            int entering = arr[i];
            int leaving = arr[i - k];
            window += entering - leaving;
            if (window >= target) {
                count++;
            }
        }
        return count;
    }
};
