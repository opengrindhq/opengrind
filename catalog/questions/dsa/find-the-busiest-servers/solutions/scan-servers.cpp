#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> busiestServers(int k, vector<int>& arrival, vector<int>& load) {
        vector<long long> freeAt(k, 0);  // the moment each server is free again
        vector<int> handled(k, 0);
        for (int i = 0; i < (int)arrival.size(); i++) {
            int start = i % k;
            int server = -1;  // nobody has taken it yet
            for (int step = 0; step < k; step++) {
                int candidate = (start + step) % k;
                if (freeAt[candidate] <= arrival[i]) {
                    server = candidate;
                    break;
                }
            }
            if (server == -1) continue;  // every server is busy: dropped
            long long finish = (long long)arrival[i] + load[i];
            freeAt[server] = finish;
            handled[server]++;
        }
        int best = *max_element(handled.begin(), handled.end());
        vector<int> busiest;
        for (int s = 0; s < k; s++)
            if (handled[s] == best) busiest.push_back(s);
        return busiest;
    }
};
