#include <vector>
#include <algorithm>
#include <cstdlib>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& arr, vector<int>& brr, long long k) {
        // Plan one: keep the order and fix every position where it stands.
        long long inPlace = 0;
        for (size_t i = 0; i < arr.size(); i++) {
            long long gap = llabs((long long)arr[i] - brr[i]);
            inPlace += gap;
        }
        // Plan two: pay k once, cut arr into single elements, and fix the gaps between sorted pairs.
        vector<int> sortedArr = arr, sortedBrr = brr;
        sort(sortedArr.begin(), sortedArr.end());
        sort(sortedBrr.begin(), sortedBrr.end());
        long long rearranged = k;
        for (size_t i = 0; i < arr.size(); i++) {
            long long pairGap = llabs((long long)sortedArr[i] - sortedBrr[i]);
            rearranged += pairGap;
        }
        return min(inPlace, rearranged);
    }
};
