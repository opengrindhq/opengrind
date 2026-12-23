#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMeetings(vector<int>& starts, vector<int>& ends) {
        int n = (int)starts.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return ends[a] < ends[b]; });
        int count = 0, lastEnd = -1;
        for (int i : order) {
            // Every meeting taken so far ends by lastEnd, so one comparison is enough.
            if (starts[i] > lastEnd) {
                count++;
                lastEnd = ends[i];
            }
        }
        return count;
    }
};
