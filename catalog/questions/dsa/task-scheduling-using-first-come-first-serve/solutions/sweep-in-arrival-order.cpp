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
        long long freeAt = 0;
        for (int i : order) {
            freeAt = max(freeAt, (long long)starts[i]) + durations[i];
            finish[i] = (int)freeAt;
        }
        return finish;
    }
};
