#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getSneakyNumbers(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        vector<int> sneaky;
        for (size_t i = 1; i < ordered.size(); i++) {
            int before = ordered[i - 1];
            int value = ordered[i];
            if (value == before) {
                sneaky.push_back(value);
            }
        }
        return sneaky;
    }
};
