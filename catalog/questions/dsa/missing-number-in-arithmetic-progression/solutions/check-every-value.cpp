#include <vector>
using namespace std;

class Solution {
public:
    int missingNumber(vector<int>& arr) {
        int n = arr.size();
        long long first = arr[0];
        long long step = (arr[n - 1] - first) / n;  // n values seen plus one missing: n steps from first to last
        for (int i = 0; i < n; i++) {
            long long value = arr[i];
            long long expected = first + i * step;
            if (value != expected) {
                return (int)expected;
            }
        }
        return arr[n - 1];  // never reached: the last value always comes after the gap
    }
};
