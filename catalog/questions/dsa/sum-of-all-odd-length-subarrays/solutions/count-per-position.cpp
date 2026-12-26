#include <vector>
using namespace std;

class Solution {
public:
    int sumOddLengthSubarrays(vector<int>& arr) {
        int n = arr.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            int value = arr[i];
            int starts = i + 1;
            int ends = n - i;
            int pairs = starts * ends;
            int count = (pairs + 1) / 2;
            int share = value * count;
            total += share;
        }
        return total;
    }
};
