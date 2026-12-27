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
            long long cost = x < 0 ? -(long long)x : (long long)x;  // what the largest sum loses if we change our mind about x
            values.push_back(cost);
        }
        sort(values.begin(), values.end());
        // Each heap entry is (drop, index of the largest value in the drop); the empty drop comes first.
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        heap.push(make_pair(0LL, -1));
        long long answer = total;
        for (int step = 0; step < k; step++) {
            pair<long long, int> top = heap.top();
            heap.pop();
            long long drop = top.first;
            int i = top.second;
            answer = total - drop;
            if (i + 1 < n) {
                long long value = values[i + 1];
                long long added = drop + value;
                heap.push(make_pair(added, i + 1));
                if (i >= 0) {
                    long long swapped = drop - values[i] + value;
                    heap.push(make_pair(swapped, i + 1));
                }
            }
        }
        return answer;
    }
};
