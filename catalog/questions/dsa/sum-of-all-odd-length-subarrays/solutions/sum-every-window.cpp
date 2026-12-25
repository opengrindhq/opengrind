#include <vector>
using namespace std;

class Solution {
public:
    int sumOddLengthSubarrays(vector<int>& arr) {
        int n = arr.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                int length = end - start + 1;
                if (length % 2 == 1) {
                    int window = 0;
                    for (int i = start; i <= end; i++) {
                        window += arr[i];
                    }
                    total += window;
                }
            }
        }
        return total;
    }
};
