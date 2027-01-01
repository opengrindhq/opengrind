#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countMixedContainers(vector<int>& container, vector<int>& timestamp, vector<int>& limit) {
        int n = container.size();
        unordered_set<int> risen, fallen;
        for (int i = 0; i < n; i++) {
            int before = -1;
            for (int j = 0; j < n; j++) {
                if (container[j] == container[i] && timestamp[j] < timestamp[i]) {
                    if (before == -1 || timestamp[j] > timestamp[before]) before = j;
                }
            }
            if (before != -1) {
                if (limit[i] > limit[before]) risen.insert(container[i]);
                else if (limit[i] < limit[before]) fallen.insert(container[i]);
            }
        }
        unordered_set<int> both;
        for (int cid : risen) {
            if (fallen.count(cid)) both.insert(cid);
        }
        return both.size();
    }
};
