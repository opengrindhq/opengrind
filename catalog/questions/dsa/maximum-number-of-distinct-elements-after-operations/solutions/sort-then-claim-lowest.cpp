#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistinctElements(vector<int>& nums, int k) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        long long last = -(1LL << 60);
        int count = 0;
        for (int x : values) {
            long long spot = max((long long)x - k, last + 1);
            if (spot <= (long long)x + k) {
                count++;
                last = spot;
            }
        }
        return count;
    }
};
