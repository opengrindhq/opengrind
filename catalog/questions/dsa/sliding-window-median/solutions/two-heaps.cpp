#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> medianSlidingWindow(vector<int>& nums, int k) {
        using Entry = pair<long long, int>;  // (value, index)
        int n = nums.size();
        priority_queue<Entry> low;                                     // max-heap: the smaller half
        priority_queue<Entry, vector<Entry>, greater<Entry>> high;     // min-heap: the larger half
        vector<int> side(n, 0);                                        // 0 = low, 1 = high
        int lowLive = 0;
        vector<double> out;
        for (int i = 0; i < n; i++) {
            long long x = nums[i];
            int left = i - k + 1;
            if (i >= k && side[i - k] == 0) lowLive--;
            while (!low.empty() && low.top().second < left) low.pop();
            while (!high.empty() && high.top().second < left) high.pop();
            if (lowLive > 0 && x <= low.top().first) {
                low.push({x, i});
                side[i] = 0;
                lowLive++;
            } else {
                high.push({x, i});
                side[i] = 1;
            }
            int want = (min(i + 1, k) + 1) / 2;
            while (true) {
                while (!low.empty() && low.top().second < left) low.pop();
                while (!high.empty() && high.top().second < left) high.pop();
                if (lowLive > want) {
                    Entry e = low.top();
                    low.pop();
                    lowLive--;
                    high.push(e);
                    side[e.second] = 1;
                } else if (lowLive < want) {
                    Entry e = high.top();
                    high.pop();
                    low.push(e);
                    lowLive++;
                    side[e.second] = 0;
                } else {
                    break;
                }
            }
            if (i >= k - 1) {
                if (k % 2 == 1) out.push_back((double)low.top().first);
                else out.push_back((low.top().first + high.top().first) / 2.0);
            }
        }
        return out;
    }
};
