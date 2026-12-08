#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long kSum(vector<int>& nums, int k) {
        int n = nums.size();
        long long total = 0;
        vector<long long> values;
        for (int x : nums) {
            if (x > 0) total += x;
            values.push_back(x < 0 ? -(long long)x : (long long)x);
        }
        sort(values.begin(), values.end());
        // Each heap entry is (drop, index of the largest value in the drop); the empty drop comes first.
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        heap.push(make_pair(0LL, -1));
        long long drop = 0;
        for (int step = 0; step < k; step++) {
            pair<long long, int> top = heap.top();
            heap.pop();
            drop = top.first;
            int i = top.second;
            if (i + 1 < n) {
                heap.push(make_pair(drop + values[i + 1], i + 1));
                if (i >= 0) heap.push(make_pair(drop - values[i] + values[i + 1], i + 1));
            }
        }
        return total - drop;
    }
};
