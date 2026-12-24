#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kthSmallestPrimeFraction(vector<int>& arr, int k) {
        int n = arr.size();
        vector<vector<int>> ordered;
        for (int i = 0; i < n; i++) {
            int top = arr[i];
            for (int j = i + 1; j < n; j++) {
                int bottom = arr[j];
                ordered.push_back({top, bottom});
            }
        }
        // Cross-multiplying compares two fractions without dividing.
        sort(ordered.begin(), ordered.end(), [](const vector<int>& a, const vector<int>& b) {
            return (long long)a[0] * b[1] < (long long)b[0] * a[1];
        });
        int position = k - 1;  // places are counted from 1, positions from 0
        return ordered[position];
    }
};
