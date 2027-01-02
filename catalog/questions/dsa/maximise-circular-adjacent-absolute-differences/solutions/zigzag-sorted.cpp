#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCircularSum(vector<int>& arr) {
        vector<int> values = arr;
        sort(values.begin(), values.end());
        int n = values.size();
        vector<int> order(n);
        int lo = 0, hi = n - 1;
        for (int i = 0; i < n; i++) {
            order[i] = (i % 2 == 0) ? values[lo++] : values[hi--];
        }
        int total = 0;
        for (int i = 0; i < n; i++) {
            int j = (i + 1) % n;  // the next spot, back to 0 after the last
            int gap = abs(order[i] - order[j]);
            total += gap;
        }
        return total;
    }
};
