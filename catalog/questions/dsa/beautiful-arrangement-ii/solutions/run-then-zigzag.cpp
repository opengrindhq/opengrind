#include <vector>
using namespace std;

class Solution {
public:
    vector<int> constructArray(int n, int k) {
        vector<int> ans;
        for (int v = 1; v < n - k; v++) {
            ans.push_back(v);
        }
        int lo = n - k, hi = n;
        bool takeLow = true;
        while (lo <= hi) {
            ans.push_back(takeLow ? lo++ : hi--);
            takeLow = !takeLow;
        }
        return ans;
    }
};
