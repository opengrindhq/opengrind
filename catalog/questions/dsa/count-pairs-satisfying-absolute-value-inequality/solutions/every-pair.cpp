#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& nums) {
        long long total = 0;
        int n = nums.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long long x = nums[i], y = nums[j];
                long long near = min(llabs(x - y), llabs(x + y));
                long long far = max(llabs(x - y), llabs(x + y));
                long long smaller = min(llabs(x), llabs(y));
                long long larger = max(llabs(x), llabs(y));
                if (near <= smaller && far >= larger) total++;
            }
        }
        return total;
    }
};
