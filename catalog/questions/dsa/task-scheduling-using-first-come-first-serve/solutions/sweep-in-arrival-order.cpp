#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> completionTimes(vector<int>& starts, vector<int>& durations) {
        int n = starts.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) {
            return starts[a] != starts[b] ? starts[a] < starts[b] : a < b;
        });
        vector<int> finish(n);
        int freeAt = 0;  // when the processor can take another task
        for (int i : order) {
            int begin = max(freeAt, starts[i]);  // wait for the processor, or for the task to arrive
            freeAt = begin + durations[i];
            finish[i] = freeAt;
        }
        return finish;
    }
};
