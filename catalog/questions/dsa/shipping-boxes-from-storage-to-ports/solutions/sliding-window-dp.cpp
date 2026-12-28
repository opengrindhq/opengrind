#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int minTrips(vector<vector<int>>& boxes, int portsCount, int maxBoxes, int maxWeight) {
        int n = boxes.size();
        vector<long long> weightBefore(n + 1, 0);  // weightBefore[b]: the weight of every box before box b
        vector<int> changes(n, 0);  // changes[b]: how many times the port changes from box 0 to box b
        for (int b = 0; b < n; b++) {
            weightBefore[b + 1] = weightBefore[b] + boxes[b][1];
            if (b > 0) {
                changes[b] = changes[b - 1] + (boxes[b][0] != boxes[b - 1][0] ? 1 : 0);
            }
        }
        vector<int> fewest(n + 1, 0);  // fewest[b]: the fewest trips that deliver every box before box b
        vector<int> price(n, 0);  // price[b]: what starting a load at box b costs, before the part every start pays
        deque<int> starts;  // the starts still worth using, their prices rising from front to back
        int earliest = 0;
        for (int last = 0; last < n; last++) {
            price[last] = fewest[last] - changes[last];
            while (!starts.empty() && price[starts.back()] >= price[last]) {
                starts.pop_back();  // no cheaper than box last, and it stops fitting sooner
            }
            starts.push_back(last);
            while (last - earliest + 1 > maxBoxes || weightBefore[last + 1] - weightBefore[earliest] > maxWeight) {
                earliest++;
            }
            while (starts.front() < earliest) {
                starts.pop_front();  // a load from here is over a limit, now and for every later box
            }
            int start = starts.front();
            fewest[last + 1] = price[start] + changes[last] + 2;
        }
        return fewest[n];
    }
};
