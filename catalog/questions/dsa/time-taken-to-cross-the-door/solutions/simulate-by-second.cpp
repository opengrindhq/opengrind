#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> doorCrossingTimes(vector<int>& arrival, vector<int>& state) {
        int n = arrival.size();
        deque<int> queues[2];
        vector<int> ans(n, 0);
        int t = 0, i = 0, served = 0;
        int lastDir = 1, lastTime = -2;
        while (served < n) {
            if (queues[0].empty() && queues[1].empty() && arrival[i] > t) t = arrival[i];
            while (i < n && arrival[i] <= t) {
                queues[state[i]].push_back(i);
                i++;
            }
            int previous = t - 1;
            int first = (lastTime == previous) ? lastDir : 1;
            int d = queues[first].empty() ? 1 - first : first;
            int person = queues[d].front();
            ans[person] = t;
            queues[d].pop_front();
            served++;
            lastDir = d;
            lastTime = t;
            t++;
        }
        return ans;
    }
};
