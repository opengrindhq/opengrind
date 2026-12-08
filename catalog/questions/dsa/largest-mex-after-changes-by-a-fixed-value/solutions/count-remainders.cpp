#include <vector>
using namespace std;

class Solution {
public:
    int findSmallestInteger(vector<int>& nums, int value) {
        vector<int> count(value, 0);
        for (int x : nums) {
            count[((x % value) + value) % value]++;
        }
        int k = 0;
        while (count[k % value] > 0) {
            count[k % value]--;
            k++;
        }
        return k;
    }
};
