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
        vector<int> side(n, 0);                                        // which heap each index is in: 0 = low, 1 = high
        int lowLive = 0;                                               // how many numbers of the window are in low
        vector<double> out;
        for (int i = 0; i < n; i++) {
            long long x = nums[i];
            int left = max(0, i - k + 1);  // the window is left..i
            int gone = i - k;              // the index that just left the window
            if (gone >= 0 && side[gone] == 0) lowLive--;
            // An entry whose index has left the window stays buried until it reaches a top. Drop it there.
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
            int want = (min(i + 1, k) + 1) / 2;  // low holds the extra number of an odd window
            while (true) {
                while (!low.empty() && low.top().second < left) low.pop();
                while (!high.empty() && high.top().second < left) high.pop();
                if (lowLive > want) {
                    Entry entry = low.top();
                    low.pop();
                    lowLive--;
                    high.push(entry);
                    int moved = entry.second;
                    side[moved] = 1;
                } else if (lowLive < want) {
                    Entry entry = high.top();
                    high.pop();
                    low.push(entry);
                    lowLive++;
                    int moved = entry.second;
                    side[moved] = 0;
                } else {
                    break;
                }
            }
            if (i >= k - 1) {
                double median;
                if (k % 2 == 1) median = low.top().first;
                else median = (low.top().first + high.top().first) / 2.0;
                out.push_back(median);
            }
        }
        return out;
    }
};
