#include <vector>
#include <algorithm>
#include <cstdlib>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& arr, vector<int>& brr, long long k) {
        // Fixing every position where it stands.
        long long inPlace = 0;
        for (size_t i = 0; i < arr.size(); i++) inPlace += llabs((long long)arr[i] - brr[i]);
        // One rearrangement, cut into single elements, followed by fixing the gaps between sorted pairs.
        vector<int> sortedArr = arr, sortedBrr = brr;
        sort(sortedArr.begin(), sortedArr.end());
        sort(sortedBrr.begin(), sortedBrr.end());
        long long rearranged = k;
        for (size_t i = 0; i < arr.size(); i++) rearranged += llabs((long long)sortedArr[i] - sortedBrr[i]);
        return min(inPlace, rearranged);
    }
};
