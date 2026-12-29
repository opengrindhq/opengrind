#include <climits>
#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxGap(vector<int>& values, int k) {
        int n = values.size();
        int width = n - k - 1;  // the n - k values kept have this many gaps between them
        vector<int> gaps(n - 1);
        for (int i = 0; i + 1 < n; i++) gaps[i] = values[i + 1] - values[i];
        deque<int> waiting;  // positions of gaps that can still be a largest, decreasing from front to back
        int best = INT_MAX;
        for (int i = 0; i < n - 1; i++) {
            int gap = gaps[i];
            int start = max(0, i - width + 1);  // the window is start..i
            while (!waiting.empty() && gaps[waiting.back()] <= gap) waiting.pop_back();  // beaten
            waiting.push_back(i);
            if (waiting.front() < start) waiting.pop_front();  // it has left the window
            if (i >= width - 1) {
                int front = waiting.front();
                int largest = gaps[front];
                best = min(best, largest);
            }
        }
        return best;
    }
};
