#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int xorSumOfAndPairs(vector<int>& arr1, vector<int>& arr2) {
        int highest = max(*max_element(arr1.begin(), arr1.end()), *max_element(arr2.begin(), arr2.end()));
        int result = 0;
        for (int bit = 0; (highest >> bit) > 0; bit++) {
            int place = 1 << bit;
            long long ones1 = 0, ones2 = 0;
            for (int a : arr1) ones1 += a >> bit & 1;
            for (int b : arr2) ones2 += b >> bit & 1;
            // A pair keeps this bit only when both of its numbers have it.
            long long pairs = ones1 * ones2;
            if (pairs % 2 == 1) result += place;
        }
        return result;
    }
};
