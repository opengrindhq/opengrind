#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int findBestValue(vector<int>& arr, int target) {
        int largest = *max_element(arr.begin(), arr.end());
        int bestValue = 0;
        long long bestGap = -1;
        for (int value = 0; value <= largest; value++) {
            long long total = 0;
            for (int a : arr) total += min(a, value);
            long long gap = llabs(total - target);
            if (bestGap < 0 || gap < bestGap) {
                bestValue = value;
                bestGap = gap;
            }
        }
        return bestValue;
    }
};
