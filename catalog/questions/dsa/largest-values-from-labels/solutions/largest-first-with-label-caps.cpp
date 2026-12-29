#include <algorithm>
#include <functional>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestValsFromLabels(vector<int>& values, vector<int>& labels, int numWanted, int useLimit) {
        vector<pair<int, int>> items;
        for (size_t i = 0; i < values.size(); i++) {
            items.push_back(make_pair(values[i], labels[i]));
        }
        sort(items.begin(), items.end(), greater<pair<int, int>>());
        map<int, int> used;
        int total = 0;
        int picked = 0;
        for (size_t i = 0; i < items.size() && picked < numWanted; i++) {
            int value = items[i].first;
            int label = items[i].second;
            int count = used[label];
            if (count < useLimit) {
                used[label] = count + 1;
                total += value;
                picked++;
            }
        }
        return total;
    }
};
