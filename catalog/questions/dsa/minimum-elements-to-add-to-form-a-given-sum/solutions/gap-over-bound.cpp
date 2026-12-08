#include <vector>
using namespace std;

class Solution {
public:
    int minElements(vector<int>& nums, int limit, int goal) {
        long long sum = 0;
        for (int x : nums) sum += x;
        long long gap = goal > sum ? (long long)goal - sum : sum - (long long)goal;
        // Each new value closes at most `limit` of the gap, so round the number of values up.
        return (int)((gap + limit - 1) / limit);
    }
};
