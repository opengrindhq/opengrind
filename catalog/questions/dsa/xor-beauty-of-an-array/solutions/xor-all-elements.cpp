#include <vector>
using namespace std;

class Solution {
public:
    int xorBeauty(vector<int>& nums) {
        int answer = 0;
        for (int x : nums) {
            answer ^= x;
        }
        return answer;
    }
};
