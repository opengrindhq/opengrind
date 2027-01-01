#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> transformAfterK(vector<int>& arr, int k) {
        vector<long long> values(arr.begin(), arr.end());
        for (int roundNo = 1; roundNo <= k; roundNo++) {
            long long largest = *max_element(values.begin(), values.end());
            for (auto& x : values) x = largest - x;
        }
        return values;
    }
};
