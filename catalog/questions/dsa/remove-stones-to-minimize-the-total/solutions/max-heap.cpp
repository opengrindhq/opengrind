#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minStoneSum(vector<int>& piles, int k) {
        priority_queue<int> heap(piles.begin(), piles.end());
        for (int op = 0; op < k; op++) {
            int size = heap.top();
            heap.pop();
            int removed = size / 2;
            int kept = size - removed;  // an odd pile keeps the larger part
            heap.push(kept);
        }
        int total = 0;
        while (!heap.empty()) {
            total += heap.top();
            heap.pop();
        }
        return total;
    }
};
