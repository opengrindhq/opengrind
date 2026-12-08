#include <cmath>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    long long pickGifts(vector<int>& gifts, int k) {
        priority_queue<long long> heap(gifts.begin(), gifts.end());
        for (int step = 0; step < k; step++) {
            long long top = heap.top();
            heap.pop();
            heap.push((long long)sqrt((double)top));
        }
        long long total = 0;
        while (!heap.empty()) {
            total += heap.top();
            heap.pop();
        }
        return total;
    }
};
