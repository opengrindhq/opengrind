#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& nums, int x) {
        int n = nums.size();
        long long answer = -1;
        for (int k = 0; k < n; k++) {
            vector<int> cheapest(n);
            long long buying = 0;
            for (int kind = 0; kind < n; kind++) {
                // Every price this kind has had during shifts 0 to k.
                int price = nums[kind];
                for (int t = 1; t <= k; t++) {
                    price = min(price, nums[(kind - t + n) % n]);
                }
                cheapest[kind] = price;
                buying += price;
            }
            long long shifting = (long long)k * x;
            long long total = buying + shifting;
            if (answer == -1 || total < answer) answer = total;
        }
        return answer;
    }
};
