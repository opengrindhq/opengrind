#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> sumAtMost(vector<int>& arr, vector<int>& queries) {
        vector<int> values(arr);
        sort(values.begin(), values.end());
        vector<long long> prefix = {0};  // prefix[k] is the sum of the first k sorted values
        for (int v : values) {
            prefix.push_back(prefix.back() + v);
        }

        vector<long long> out;
        for (int q : queries) {
            // The first lo values are at most q. Every value from index hi on is greater.
            int lo = 0, hi = values.size();
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (values[mid] <= q) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            out.push_back(prefix[lo]);
        }
        return out;
    }
};
