#include <vector>
using namespace std;

class Solution {
public:
    int maximumBitwiseAnd(vector<int>& nums) {
        int answer = 0;
        for (int bit = 29; bit >= 0; bit--) {
            int candidate = answer | (1 << bit);
            int count = 0;
            for (int x : nums) {
                if ((x & candidate) == candidate) count++;
            }
            if (count >= 2) answer = candidate;
        }
        return answer;
    }
};
