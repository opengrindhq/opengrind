#include <algorithm>
#include <climits>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDeviation(vector<int>& nums) {
        // Double every odd value once. From here on, values can only go down.
        priority_queue<int> heap;
        int low = INT_MAX;
        for (int x : nums) {
            int v = x % 2 ? x * 2 : x;
            heap.push(v);
            low = min(low, v);
        }
        int best = INT_MAX;
        while (true) {
            int top = heap.top();
            heap.pop();
            best = min(best, top - low);
            if (top % 2) break;
            top /= 2;
            heap.push(top);
            low = min(low, top);
        }
        return best;
    }
};
