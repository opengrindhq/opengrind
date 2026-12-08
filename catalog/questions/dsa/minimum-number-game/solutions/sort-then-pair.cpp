#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numberGame(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        vector<int> arr;
        for (size_t i = 0; i < ordered.size(); i += 2) {
            arr.push_back(ordered[i + 1]);
            arr.push_back(ordered[i]);
        }
        return arr;
    }
};
