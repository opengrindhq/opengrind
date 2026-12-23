#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumSubarrayMins(vector<int>& arr) {
        long long total = 0;
        int n = arr.size();
        for (int start = 0; start < n; start++) {
            int lowest = arr[start];
            for (int end = start; end < n; end++) {
                lowest = min(lowest, arr[end]);
                total += lowest;
            }
        }
        return (int)(total % 1000000007LL);
    }
};
