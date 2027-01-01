#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int k) {
        priority_queue<int, vector<int>, greater<int>> heap(nums.begin(), nums.end());
        int operations = 0;
        while (!heap.empty() && heap.top() < k) {
            heap.pop();
            operations++;
        }
        return operations;
    }
};
