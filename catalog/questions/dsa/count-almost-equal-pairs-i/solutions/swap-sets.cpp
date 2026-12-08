#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums) {
        int n = nums.size();
        vector<set<int>> options(n);
        for (int k = 0; k < n; k++) {
            string digits = to_string(nums[k]);
            options[k].insert(nums[k]);
            for (size_t i = 0; i < digits.size(); i++) {
                for (size_t j = i + 1; j < digits.size(); j++) {
                    string swapped = digits;
                    swap(swapped[i], swapped[j]);
                    options[k].insert(stoi(swapped));
                }
            }
        }
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                if (options[i].count(nums[j]) || options[j].count(nums[i])) {
                    count++;
                }
            }
        }
        return count;
    }
};
