#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& arrays, int k) {
        vector<int> gathered;
        for (const vector<int>& arr : arrays) {
            for (int v : arr) gathered.push_back(v);
        }
        vector<int> values = gathered;
        sort(values.begin(), values.end());
        // k counts from 1, and positions count from 0.
        int position = k - 1;
        return values[position];
    }
};
