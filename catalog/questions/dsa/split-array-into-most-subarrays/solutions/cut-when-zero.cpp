#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSubarrays(vector<int>& nums) {
        int count = 0;
        int current = -1;  // all bits set: the AND of an empty piece
        for (int x : nums) {
            int score = current & x;  // what the open piece scores once x joins it
            if (score == 0) {
                count++;
                current = -1;
            } else {
                current = score;
            }
        }
        return max(count, 1);  // an unfinished tail joins the last closed piece
    }
};
