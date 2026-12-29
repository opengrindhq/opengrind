#include <algorithm>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minTime(vector<int>& blocks, int split) {
        priority_queue<long long, vector<long long>, greater<long long>> heap;
        for (int b : blocks) heap.push(b);
        while (heap.size() > 1) {
            long long a = heap.top(); heap.pop();
            long long b = heap.top(); heap.pop();
            long long joined = max(a, b) + split;  // one split, then the slower of the two
            heap.push(joined);
        }
        return (int)heap.top();
    }
};
