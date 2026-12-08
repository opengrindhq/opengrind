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
            if (value > a[waiting]) {
                waiting++;
                wins++;
            }
        }
        return wins;
    }
};
