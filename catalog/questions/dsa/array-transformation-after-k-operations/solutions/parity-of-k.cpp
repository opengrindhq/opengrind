#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> transformAfterK(vector<int>& arr, int k) {
        if (k == 0) return vector<long long>(arr.begin(), arr.end());
        long long largest = *max_element(arr.begin(), arr.end());
        long long smallest = *min_element(arr.begin(), arr.end());
        vector<long long> result;
        for (int x : arr) {
            if (k % 2 == 1) result.push_back(largest - x);  // the same as after one round
            else result.push_back(x - smallest);            // the same as after two rounds
        }
        return result;
    }
};
