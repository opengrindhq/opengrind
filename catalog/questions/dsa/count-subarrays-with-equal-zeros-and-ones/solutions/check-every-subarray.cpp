#include <vector>
using namespace std;

class Solution {
public:
    int countEqualSubarrays(vector<int>& arr) {
        int n = arr.size();
        int count = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                int ones = 0;
                for (int i = start; i <= end; i++) ones += arr[i];
                int length = end - start + 1;
                if (ones * 2 == length) count++;
            }
        }
        return count;
    }
};
