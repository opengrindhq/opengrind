#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int firstMissingPositive(vector<int>& nums) {
        sort(nums.begin(), nums.end());
        int answer = 1;
        for (int x : nums) {
            if (x == answer) {
                answer++;
            } else if (x > answer) {
                break;
            }
        }
        return answer;
    }
};
