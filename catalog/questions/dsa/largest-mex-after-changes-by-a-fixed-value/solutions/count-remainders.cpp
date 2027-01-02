#include <vector>
using namespace std;

class Solution {
public:
    int findSmallestInteger(vector<int>& nums, int value) {
        vector<int> count(value, 0);
        for (int x : nums) {
            int group = ((x % value) + value) % value;
            count[group]++;
        }
        int k = 0;
        int needed = 0;
        while (count[needed] > 0) {
            count[needed]--;
            k++;
            needed = k % value;
        }
        return k;
    }
};
