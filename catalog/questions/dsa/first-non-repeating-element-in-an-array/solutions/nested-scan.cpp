#include <vector>
using namespace std;

class Solution {
public:
    int firstUnique(vector<int>& nums) {
        for (int value : nums) {
            int count = 0;
            for (int other : nums) {  // reads the whole list
                if (other == value) count++;
            }
            if (count == 1) return value;
        }
        return -1;
    }
};
