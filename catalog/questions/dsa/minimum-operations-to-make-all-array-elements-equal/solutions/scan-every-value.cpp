#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minOperations(vector<int>& nums, vector<int>& queries) {
        vector<long long> answers;
        for (int target : queries) {
            long long steps = 0;
            for (int value : nums) steps += abs(value - target);
            answers.push_back(steps);
        }
        return answers;
    }
};
