#include <functional>
#include <queue>
#include <vector>
using namespace std;

class KthLargest {
    int k;
    // The k largest values so far; top() is the smallest of them.
    priority_queue<int, vector<int>, greater<int>> top;

public:
    KthLargest(int k, vector<int>& nums) : k(k) {
        for (int x : nums) add(x);
    }

    int add(int val) {
        if ((int)top.size() < k) {
            top.push(val);
        } else if (val > top.top()) {
            top.pop();
            top.push(val);
        }
        return top.top();
    }
};
