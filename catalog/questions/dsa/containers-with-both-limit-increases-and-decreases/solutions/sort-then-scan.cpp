#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countMixedContainers(vector<int>& container, vector<int>& timestamp, vector<int>& limit) {
        int n = container.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (container[a] != container[b]) return container[a] < container[b];
            return timestamp[a] < timestamp[b];
        });
        int count = 0;
        int i = 0;
        while (i < n) {
            int cid = container[order[i]];
            bool rose = false, fell = false;
            int j = i;
            while (j < n && container[order[j]] == cid) {
                if (j > i) {
                    int prev = limit[order[j - 1]];
                    int cur = limit[order[j]];
                    if (cur > prev) rose = true;
                    else if (cur < prev) fell = true;
                }
                j++;
            }
            if (rose && fell) count++;
            i = j;
        }
        return count;
    }
};
