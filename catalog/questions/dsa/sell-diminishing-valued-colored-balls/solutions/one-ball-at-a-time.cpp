#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& inventory, int orders) {
        priority_queue<int> heap(inventory.begin(), inventory.end());
        long long total = 0;
        for (int sale = 0; sale < orders; sale++) {
            int top = heap.top();
            heap.pop();
            total += top;
            heap.push(top - 1);
        }
        return (int)(total % 1000000007LL);
    }
};
