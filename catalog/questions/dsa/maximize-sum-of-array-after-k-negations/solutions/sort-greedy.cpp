#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int largestSumAfterKNegations(vector<int>& nums, int k) {
        vector<int> arr(nums);
        sort(arr.begin(), arr.end());
        int total = 0;
        for (int x : arr) total += x;
        for (size_t i = 0; i < arr.size(); ++i) {
            if (arr[i] < 0 && k > 0) {
                arr[i] = -arr[i];
                --k;
                total += 2 * arr[i];
            }
        }
        // Flips still left mean no negative is left. Two flips of one number cancel.
        int odd = k % 2;
        int smallest = *min_element(arr.begin(), arr.end());
        int answer = total - 2 * smallest * odd;
        return answer;
    }
};
