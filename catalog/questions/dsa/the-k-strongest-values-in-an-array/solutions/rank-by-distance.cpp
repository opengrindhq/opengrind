#include <algorithm>
#include <cstdlib>
#include <functional>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getStrongest(vector<int>& arr, int k) {
        vector<int> ordered = arr;
        sort(ordered.begin(), ordered.end());
        int middle = ((int)ordered.size() - 1) / 2;
        int centre = ordered[middle];
        vector<pair<int, int>> measured;
        for (int value : ordered) {
            int distance = abs(value - centre);
            measured.push_back({distance, value});
        }
        // Farthest first, and on a tie the bigger value first.
        vector<pair<int, int>> ranked = measured;
        sort(ranked.begin(), ranked.end(), greater<pair<int, int>>());
        vector<int> picked;
        for (int i = 0; i < k; i++) {
            picked.push_back(ranked[i].second);
        }
        return picked;
    }
};
