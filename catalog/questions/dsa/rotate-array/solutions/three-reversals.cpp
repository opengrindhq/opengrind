#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void rotate(vector<int>& nums, int k) {
        int n = nums.size();
        k %= n;  // full turns change nothing
        reverseRange(nums, 0, n - 1);  // the last k values come to the front, backwards
        reverseRange(nums, 0, k - 1);
        reverseRange(nums, k, n - 1);
    }

private:
    void reverseRange(vector<int>& nums, int start, int end) {
        int i = start, j = end;
        while (i < j) {
            swap(nums[i], nums[j]);
            i++;
            j--;
        }
    }
};
