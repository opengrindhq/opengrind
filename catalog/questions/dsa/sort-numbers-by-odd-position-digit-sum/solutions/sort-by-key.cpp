#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    static int oddPositionDigitSum(int n) {
        string digits = to_string(n);
        int sum = 0;
        for (size_t i = 0; i < digits.size(); i += 2) {
            sum += digits[i] - '0';
        }
        return sum;
    }

    vector<int> sortByOddPositionDigitSum(vector<int>& nums) {
        sort(nums.begin(), nums.end(), [](int a, int b) {
            int scoreA = oddPositionDigitSum(a), scoreB = oddPositionDigitSum(b);
            return scoreA != scoreB ? scoreA < scoreB : a < b;
        });
        return nums;
    }
};
