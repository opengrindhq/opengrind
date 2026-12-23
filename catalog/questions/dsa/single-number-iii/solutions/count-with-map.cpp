#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> singleNumber(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int value : nums) {
            int copies = counts[value] + 1; // a new entry starts at 0
            counts[value] = copies;
        }
        vector<int> out;
        for (auto& [value, count] : counts) {
            if (count == 1) {
                out.push_back(value);
            }
        }
        return out;
    }
};
