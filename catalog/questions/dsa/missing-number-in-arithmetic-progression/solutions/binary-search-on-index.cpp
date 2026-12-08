#include <vector>
using namespace std;

class Solution {
public:
    int missingNumber(vector<int>& arr) {
        long long first = arr[0];
        int n = arr.size();
        long long step = ((long long)arr[n - 1] - first) / n;
        int lo = 0, hi = n - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (arr[mid] == first + mid * step) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return (int)(first + lo * step);
    }
};
