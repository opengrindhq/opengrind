#include <vector>
using namespace std;

class Solution {
public:
    int countSubarraysWithXor(vector<int>& arr, int target) {
        int total = 0;
        int n = arr.size();
        for (int start = 0; start < n; start++) {
            int acc = 0;
            for (int end = start; end < n; end++) {
                acc ^= arr[end]; // the XOR of the subarray from start to end
                if (acc == target) total++;
            }
        }
        return total;
    }
};
