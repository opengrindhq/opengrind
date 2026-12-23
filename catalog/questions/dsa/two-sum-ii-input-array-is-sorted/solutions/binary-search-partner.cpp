#include <vector>
using namespace std;

class Solution {
public:
    vector<int> twoSum(vector<int>& numbers, int target) {
        int n = (int)numbers.size();
        for (int i = 0; i < n; i++) {
            int lo = i + 1, hi = n - 1;
            int want = target - numbers[i];
            while (lo <= hi) {
                int mid = (lo + hi) / 2;
                if (numbers[mid] == want) {
                    return {i + 1, mid + 1};
                }
                if (numbers[mid] < want) {
                    lo = mid + 1;
                } else {
                    hi = mid - 1;
                }
            }
        }
        return {};
    }
};
