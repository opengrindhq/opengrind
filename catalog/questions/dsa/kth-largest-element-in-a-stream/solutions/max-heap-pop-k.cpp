#include <queue>
#include <vector>
using namespace std;

class KthLargest {
    int k;
    priority_queue<int> heap;  // every value so far, a max-heap: top() is the largest

public:
    KthLargest(int k, vector<int>& nums) : k(k), heap(nums.begin(), nums.end()) {}

    int add(int val) {
        heap.push(val);
        vector<int> popped;
        for (int i = 0; i < k; i++) {
            popped.push_back(heap.top());
            heap.pop();
        }
        // Later calls still need the popped values, so they all go back.
        for (int item : popped) heap.push(item);
        return popped.back();
    }
};
