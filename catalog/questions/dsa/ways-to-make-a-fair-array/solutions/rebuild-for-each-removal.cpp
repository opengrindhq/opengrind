#include <vector>
using namespace std;

class Solution {
public:
    int waysToMakeFair(vector<int>& nums) {
        int count = 0;
        for (size_t skip = 0; skip < nums.size(); skip++) {
            vector<int> rest;
            for (size_t j = 0; j < nums.size(); j++) {
                if (j != skip) rest.push_back(nums[j]);
            }
            long long evenSum = 0;
            long long oddSum = 0;
            for (size_t j = 0; j < rest.size(); j++) {
                if (j % 2 == 0) {
                    evenSum += rest[j];
                } else {
                    oddSum += rest[j];
                }
            }
            if (evenSum == oddSum) {
                count++;
            }
        }
        return count;
    }
};
