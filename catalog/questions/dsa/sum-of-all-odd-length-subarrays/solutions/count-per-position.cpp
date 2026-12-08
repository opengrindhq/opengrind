#include <vector>
using namespace std;

class Solution {
public:
    int sumOddLengthSubarrays(vector<int>& arr) {
        int n = arr.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            int left = i + 1;
            int right = n - i;
            total += arr[i] * ((left * right + 1) / 2);
        }
        return total;
    }
};
