#include <algorithm>
#include <vector>
using namespace std;

class MedianFinder {
    vector<int> nums;  // in the order they arrived

public:
    MedianFinder() {}

    void addNum(int num) {
        nums.push_back(num);
    }

    double findMedian() {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int mid = ordered.size() / 2;
        if (ordered.size() % 2) return ordered[mid];
        return (ordered[mid - 1] + ordered[mid]) / 2.0;
    }
};
