#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximizeGreatness(vector<int>& nums) {
        vector<int> a = nums;
        sort(a.begin(), a.end());
        int waiting = 0, wins = 0;
        for (int value : a) {
            int target = a[waiting];
            if (value > target) {
                waiting++;
                wins++;
            }
        }
        return wins;
    }
};
