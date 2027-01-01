#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minElement(vector<int>& nums) {
        vector<int> newNums;
        for (int x : nums) {
            string digits = to_string(x);
            int total = 0;
            for (char ch : digits) {
                total += ch - '0';
            }
            newNums.push_back(total);
        }
        return *min_element(newNums.begin(), newNums.end());
    }
};
