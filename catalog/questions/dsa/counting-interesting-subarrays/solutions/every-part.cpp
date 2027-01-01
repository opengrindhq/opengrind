#include <vector>
using namespace std;

class Solution {
public:
    long long countInterestingSubarrays(vector<int>& nums, int modulo, int k) {
        int n = nums.size();
        long long answer = 0;
        for (int start = 0; start < n; start++) {
            int marks = 0;  // marked positions in the part from start to end
            for (int end = start; end < n; end++) {
                int mark = nums[end] % modulo == k ? 1 : 0;
                marks += mark;
                int remainder = marks % modulo;
                if (remainder == k) answer++;
            }
        }
        return answer;
    }
};
