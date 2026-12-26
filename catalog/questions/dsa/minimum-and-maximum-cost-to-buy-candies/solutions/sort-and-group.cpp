#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minMaxCandyCost(vector<long long>& costs, int k) {
        vector<long long> a = costs;
        sort(a.begin(), a.end());
        int n = a.size();
        long long least = 0;
        int lo = 0, hi = n - 1;
        while (lo <= hi) {
            long long paid = a[lo];
            least += paid;
            lo++;
            hi -= k;
        }
        long long most = 0;
        lo = 0;
        hi = n - 1;
        while (lo <= hi) {
            long long paid = a[hi];
            most += paid;
            hi--;
            lo += k;
        }
        return {least, most};
    }
};
