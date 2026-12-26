#include <cmath>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long pickGifts(vector<int>& gifts, int k) {
        priority_queue<int> heap(gifts.begin(), gifts.end());  // the biggest pile is on top
        for (int second = 0; second < k; second++) {
            int before = heap.top();
            int after = (int)sqrt((double)before);
            heap.pop();
            heap.push(after);
        }
        long long total = 0;
        while (!heap.empty()) {
            total += heap.top();
            heap.pop();
        }
        return total;
    }
};
