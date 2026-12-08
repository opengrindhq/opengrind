#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minStoneSum(vector<int>& piles, int k) {
        priority_queue<int> heap(piles.begin(), piles.end());
        for (int i = 0; i < k; i++) {
            int top = heap.top();
            heap.pop();
            // Removing floor(top / 2) leaves top - top / 2 stones in the pile.
            heap.push(top - top / 2);
        }
        long long total = 0;
        while (!heap.empty()) {
            total += heap.top();
            heap.pop();
        }
        return (int)total;
    }
};
