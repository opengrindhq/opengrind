#include <vector>
using namespace std;

class Solution {
public:
    int totalSteps(vector<int>& nums) {
        vector<int> arr = nums;
        int steps = 0;
        while (true) {
            // An element survives the step unless it is smaller than the element before it in the current array.
            vector<int> kept;
            for (size_t i = 0; i < arr.size(); i++) {
                if (i == 0 || arr[i] >= arr[i - 1]) kept.push_back(arr[i]);
            }
            if (kept.size() == arr.size()) return steps;
            arr = kept;
            steps++;
        }
    }
};
