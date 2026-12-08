#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long makeSubKSumEqual(vector<int>& arr, int k) {
        int n = arr.size();
        // Equal window sums force arr[i] == arr[(i + k) % n], so each class of indices mod gcd(n, k) holds one value.
        int groups = gcd(n, k);
        long long total = 0;
        for (int start = 0; start < groups; start++) {
            vector<long long> values;
            for (int i = start; i < n; i += groups) {
                values.push_back(arr[i]);
            }
            sort(values.begin(), values.end());
            long long middle = values[values.size() / 2];
            for (long long v : values) {
                total += v > middle ? v - middle : middle - v;
            }
        }
        return total;
    }
};
