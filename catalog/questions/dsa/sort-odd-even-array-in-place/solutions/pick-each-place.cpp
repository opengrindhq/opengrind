#include <utility>
#include <vector>
using namespace std;

class Solution {
    bool goesBefore(int a, int b) {
        if (a % 2 != b % 2) return a % 2 == 1;  // an odd value goes before an even one
        return a % 2 == 1 ? a > b : a < b;
    }

public:
    void sortOddEven(vector<int>& nums) {
        int n = nums.size();
        for (int place = 0; place < n; place++) {
            int best = place;
            for (int j = place + 1; j < n; j++) {
                if (goesBefore(nums[j], nums[best])) best = j;
            }
            swap(nums[place], nums[best]);
        }
    }
};
