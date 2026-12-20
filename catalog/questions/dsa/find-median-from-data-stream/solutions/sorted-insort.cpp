#include <algorithm>
#include <vector>
using namespace std;

class MedianFinder {
    vector<int> nums;  // kept in ascending order

public:
    MedianFinder() {}

    void addNum(int num) {
        // Binary search finds the place; every number after it shifts one right.
        int at = upper_bound(nums.begin(), nums.end(), num) - nums.begin();
        nums.insert(nums.begin() + at, num);
    }

    double findMedian() {
        int mid = nums.size() / 2;
        if (nums.size() % 2) return nums[mid];
        return (nums[mid - 1] + nums[mid]) / 2.0;
    }
};
