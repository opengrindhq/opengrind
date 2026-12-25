#include <cstdint>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> prefixesDivBy5(vector<int>& nums) {
        vector<bool> answer;
        for (int i = 0; i < (int)nums.size(); i++) {
            // C++ has no built-in big number, so the value is kept in 32-bit parts, lowest part first.
            vector<uint32_t> value(i / 32 + 1, 0);
            for (int j = 0; j <= i; j++) {
                int place = i - j;
                value[place / 32] |= (uint32_t)nums[j] << (place % 32);
            }
            // Ordinary long division of the rebuilt value by 5, from the highest part down.
            uint64_t remainder = 0;
            for (int part = i / 32; part >= 0; part--) {
                remainder = ((remainder << 32) | value[part]) % 5;
            }
            answer.push_back(remainder == 0);
        }
        return answer;
    }
};
