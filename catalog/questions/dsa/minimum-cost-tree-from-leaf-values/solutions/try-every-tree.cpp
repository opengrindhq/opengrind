#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int mctFromLeafValues(vector<int>& arr) {
        int least = best(arr, 0, (int)arr.size() - 1);
        return least;
    }

private:
    // Cheapest tree over the leaves at positions i through j.
    int best(const vector<int>& arr, int i, int j) {
        if (i == j) return 0;
        int cheapest = INT_MAX;
        for (int k = i; k < j; k++) {
            // The root splits the leaves after position k.
            int before = best(arr, i, k);
            int after = best(arr, k + 1, j);
            int left = *max_element(arr.begin() + i, arr.begin() + k + 1);
            int right = *max_element(arr.begin() + k + 1, arr.begin() + j + 1);
            int join = left * right;
            int total = before + after + join;
            cheapest = min(cheapest, total);
        }
        return cheapest;
    }
};
