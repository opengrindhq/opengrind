#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countInterestingSubarrays(vector<int>& nums, int modulo, int k) {
        unordered_map<long long, long long> seen;  // how many earlier running counts had each remainder
        seen[0] = 1;                               // the empty start, before the first position
        long long count = 0;                       // running count of marked positions, kept mod modulo
        long long answer = 0;
        for (int x : nums) {
            if (x % modulo == k) count = (count + 1) % modulo;
            answer += seen[((count - k) % modulo + modulo) % modulo];
            seen[count]++;
        }
        return answer;
    }
};
