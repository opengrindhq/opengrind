#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortByParitySlots(vector<int>& nums) {
        vector<int> result = nums;
        for (size_t evenSlot = 0; evenSlot < result.size(); evenSlot += 2) {
            if (result[evenSlot] % 2 == 1) {
                size_t oddSlot = 1;  // start the search again from the first odd slot
                while (result[oddSlot] % 2 == 1) oddSlot += 2;
                swap(result[evenSlot], result[oddSlot]);
            }
        }
        return result;
    }
};
