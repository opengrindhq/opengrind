#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestChair(vector<vector<int>>& times, int targetFriend) {
        int n = times.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return times[a][0] < times[b][0]; });

        vector<int> leavesAt;  // leavesAt[c] is when the friend now on chair c leaves
        for (int i : order) {
            int arrive = times[i][0];
            int leave = times[i][1];
            int chair = 0;
            while (chair < (int)leavesAt.size() && leavesAt[chair] > arrive) chair++;
            if (chair == (int)leavesAt.size()) {
                leavesAt.push_back(leave);
            } else {
                leavesAt[chair] = leave;
            }
            if (i == targetFriend) return chair;
        }
        return -1;
    }
};
