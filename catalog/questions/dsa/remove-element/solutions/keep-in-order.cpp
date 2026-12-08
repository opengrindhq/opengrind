#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeElement(vector<int>& nums, int val) {
        vector<int> kept;
        for (int number : nums) {
            if (number != val) {
                kept.push_back(number);
            }
        }
        return kept;
    }
};
