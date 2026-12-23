#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    long long countOperationsToEmptyArray(vector<int>& nums) {
        deque<int> queue(nums.begin(), nums.end());
        vector<int> values = nums;
        sort(values.begin(), values.end());
        long long operations = 0;
        for (int smallest : values) {
            long long rotations = 0;
            while (queue.front() != smallest) {
                queue.push_back(queue.front());
                queue.pop_front();
                rotations++;
            }
            queue.pop_front();
            operations += rotations + 1;
        }
        return operations;
    }
};
