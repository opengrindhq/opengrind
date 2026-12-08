#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumProduct(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        priority_queue<long long, vector<long long>, greater<long long>> heap;
        for (int x : nums) heap.push(x);
        for (int step = 0; step < k; step++) {
            long long smallest = heap.top();
            heap.pop();
            heap.push(smallest + 1);
        }
        long long product = 1;
        while (!heap.empty()) {
            product = product * (heap.top() % MOD) % MOD;
            heap.pop();
        }
        return (int)product;
    }
};
