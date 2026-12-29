#include <algorithm>
#include <map>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int largestValsFromLabels(vector<int>& values, vector<int>& labels, int numWanted, int useLimit) {
        vector<int> allowed(values.size());
        iota(allowed.begin(), allowed.end(), 0);
        map<int, int> used;
        int total = 0;
        int picked = 0;
        while (!allowed.empty() && picked < numWanted) {
            auto at = max_element(allowed.begin(), allowed.end(),
                                  [&](int a, int b) { return values[a] < values[b]; });
            int best = *at;
            int value = values[best];
            int label = labels[best];
            allowed.erase(at);
            int count = used[label] + 1;
            used[label] = count;
            total += value;
            picked++;
            if (count == useLimit) {
                allowed.erase(remove_if(allowed.begin(), allowed.end(),
                                        [&](int i) { return labels[i] == label; }),
                              allowed.end());
            }
        }
        return total;
    }
};
