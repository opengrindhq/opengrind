#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestChair(vector<vector<int>>& times, int targetFriend) {
        int n = times.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return times[a][0] < times[b][0]; });

        priority_queue<int, vector<int>, greater<int>> empty;
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> seated;
        int nextNew = 0;
        for (int i : order) {
            int arrive = times[i][0];
            int leave = times[i][1];
            while (!seated.empty() && seated.top().first <= arrive) {
                empty.push(seated.top().second);
                seated.pop();
            }
            int chair;
            if (empty.empty()) {
                chair = nextNew++;
            } else {
                chair = empty.top();
                empty.pop();
            }
            if (i == targetFriend) return chair;
            seated.push({leave, chair});
        }
        return -1;
    }
};
