#include <vector>
using namespace std;

class Solution {
public:
    int countSubsets(vector<int>& values, int low, int high) {
        int n = (int)values.size();
        int count = 0;
        for (int mask = 0; mask < (1 << n); mask++) {
            long long total = 0;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) total += values[i];
            }
            if (low <= total && total <= high) count++;
        }
        return count;
    }
};
