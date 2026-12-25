#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int mostFrequentEven(vector<int>& nums) {
        vector<int> sortedNums = nums;
        sort(sortedNums.begin(), sortedNums.end());
        int bestVal = -1;
        int bestCount = 0;
        int i = 0;
        int n = sortedNums.size();
        while (i < n) {
            int val = sortedNums[i];
            if (val % 2 != 0) {
                i++;
                continue;
            }
            int j = i;
            while (j < n && sortedNums[j] == val) {
                j++;
            }
            int count = j - i;
            if (count > bestCount) {
                bestCount = count;
                bestVal = val;
            }
            i = j;
        }
        return bestVal;
    }
};
