#include <vector>
using namespace std;

class Solution {
public:
    vector<int> doorCrossingTimes(vector<int>& arrival, vector<int>& state) {
        int n = arrival.size();
        vector<int> ans(n, -1);  // -1 until the person has crossed
        int served = 0;
        int lastDir = 1, lastTime = -2;
        int t = 0;
        while (served < n) {
            int previous = t - 1;
            int first = (lastTime == previous) ? lastDir : 1;  // the direction the door favours
            vector<int> waiting, sameWay;
            for (int i = 0; i < n; i++) {
                if (arrival[i] <= t && ans[i] == -1) {
                    waiting.push_back(i);
                    if (state[i] == first) sameWay.push_back(i);
                }
            }
            if (!waiting.empty()) {
                int person = sameWay.empty() ? waiting[0] : sameWay[0];
                ans[person] = t;
                served++;
                lastDir = state[person];
                lastTime = t;
            }
            t++;
        }
        return ans;
    }
};
