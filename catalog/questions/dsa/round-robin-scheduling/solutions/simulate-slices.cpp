#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> roundRobin(vector<int>& arrival, vector<int>& burst, int quantum) {
        int n = arrival.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) {
            return arrival[a] != arrival[b] ? arrival[a] < arrival[b] : a < b;
        });
        vector<int> remaining = burst;
        vector<int> done(n, 0);
        deque<int> line;
        int now = 0, p = 0;
        while (p < n || !line.empty()) {
            if (line.empty()) now = max(now, arrival[order[p]]);
            while (p < n && arrival[order[p]] <= now) line.push_back(order[p++]);
            int i = line.front();
            line.pop_front();
            int run = min(quantum, remaining[i]);
            int start = now;
            now = start + run;
            remaining[i] -= run;
            while (p < n && arrival[order[p]] <= now) line.push_back(order[p++]);
            if (remaining[i] > 0) line.push_back(i);
            else done[i] = now;
        }
        return done;
    }
};
