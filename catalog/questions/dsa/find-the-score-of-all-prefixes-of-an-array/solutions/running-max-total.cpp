#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> findPrefixScore(vector<int>& nums) {
        vector<long long> answer;
        answer.reserve(nums.size());
        long long largest = 0;
        long long total = 0;
        for (int x : nums) {
            if (x > largest) largest = x;
            long long converted = x + largest;
            total += converted;
            answer.push_back(total);
        }
        return answer;
    }
};
