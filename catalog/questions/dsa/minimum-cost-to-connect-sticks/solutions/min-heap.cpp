#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long connectSticks(vector<int>& sticks) {
        priority_queue<long long, vector<long long>, greater<long long>> heap;
        for (int s : sticks) heap.push(s);
        long long total = 0;
        while (heap.size() > 1) {
            long long shorter = heap.top();
            heap.pop();
            long long longer = heap.top();
            heap.pop();
            long long joined = shorter + longer;
            total += joined;
            heap.push(joined);
        }
        return total;
    }
};
