#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int k) {
        priority_queue<long long, vector<long long>, greater<long long>> heap;
        for (int v : nums) heap.push(v);
        int ops = 0;
        while (heap.top() < k) {
            long long x = heap.top();
            heap.pop();
            long long y = heap.top();
            heap.pop();
            long long merged = 2 * x + y;
            heap.push(merged);
            ops++;
        }
        return ops;
    }
};
