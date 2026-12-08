#include <algorithm>
#include <initializer_list>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxJumps(vector<int>& arr, int d) {
        int n = arr.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return arr[a] < arr[b]; });
        vector<int> best(n, 1);
        for (int i : order) {
            for (int step : {1, -1}) {
                for (int x = 1; x <= d; x++) {
                    int j = i + step * x;
                    if (j < 0 || j >= n || arr[j] >= arr[i]) {
                        break;
                    }
                    best[i] = max(best[i], 1 + best[j]);
                }
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
