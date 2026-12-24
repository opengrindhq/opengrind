#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findClosestElements(vector<int>& arr, int k, int x) {
        vector<pair<int, int>> pairs;
        for (int value : arr) {
            int gap = abs(value - x);
            pairs.push_back({gap, value});
        }
        // Nearest first. On a tie the smaller value comes first.
        vector<pair<int, int>> byDistance = pairs;
        sort(byDistance.begin(), byDistance.end());
        vector<int> nearest;
        for (int i = 0; i < k; i++) nearest.push_back(byDistance[i].second);
        sort(nearest.begin(), nearest.end());
        return nearest;
    }
};
