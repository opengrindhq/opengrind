#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortArray(vector<int>& nums) {
        int n = nums.size();
        for (int start = n / 2 - 1; start >= 0; start--) siftDown(nums, start, n);
        for (int end = n - 1; end > 0; end--) {
            swap(nums[0], nums[end]);
            siftDown(nums, 0, end);
        }
        return nums;
    }

private:
    void siftDown(vector<int>& arr, int root, int end) {
        while (true) {
            int child = 2 * root + 1;
            if (child >= end) return;
            if (child + 1 < end && arr[child + 1] > arr[child]) child++;
            if (arr[root] >= arr[child]) return;
            swap(arr[root], arr[child]);
            root = child;
        }
    }
};
