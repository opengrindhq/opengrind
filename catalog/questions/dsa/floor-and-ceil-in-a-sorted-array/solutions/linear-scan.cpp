#include <vector>
using namespace std;

class Solution {
public:
    vector<int> floorAndCeil(vector<int>& nums, int x) {
        int floor = -1;
        int ceil = -1;
        for (int v : nums) {
            if (v <= x) floor = v;
            if (v >= x && ceil == -1) ceil = v;
        }
        return {floor, ceil};
    }
};
