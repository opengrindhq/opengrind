#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<int>& nums) {
        return min(cost(nums, 1), cost(nums, -1));
    }

private:
    long long cost(const vector<int>& nums, int sign) {
        priority_queue<long long> pq;
        long long total = 0;
        for (int x : nums) {
            long long y = (long long)sign * x;
            pq.push(y);
            if (pq.top() > y) {
                total += pq.top() - y;
                pq.pop();
                pq.push(y);
            }
        }
        return total;
    }
};
