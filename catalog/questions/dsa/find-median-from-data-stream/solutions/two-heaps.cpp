#include <functional>
#include <queue>
#include <vector>
using namespace std;

class MedianFinder {
    // The lower half, a max-heap: top() is its largest.
    priority_queue<int> low;
    // The upper half, a min-heap: top() is its smallest.
    priority_queue<int, vector<int>, greater<int>> high;

public:
    MedianFinder() {}

    void addNum(int num) {
        // Every number goes into the lower half, and the lower half's largest crosses to the upper half.
        low.push(num);
        int moved = low.top();
        low.pop();
        high.push(moved);
        // The lower half keeps the extra number when the count is odd.
        if (high.size() > low.size()) {
            int back = high.top();
            high.pop();
            low.push(back);
        }
    }

    double findMedian() {
        if (low.size() > high.size()) return low.top();
        return (low.top() + high.top()) / 2.0;
    }
};
