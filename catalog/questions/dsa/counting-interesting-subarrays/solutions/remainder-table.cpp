#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countInterestingSubarrays(vector<int>& nums, int modulo, int k) {
        unordered_map<int, int> seen;  // how many times each running count has come up
        seen[0] = 1;                   // the empty start counts once
        int count = 0;                 // marked positions so far, kept mod modulo
        long long answer = 0;
        for (int x : nums) {
            int mark = x % modulo == k ? 1 : 0;
            count = (count + mark) % modulo;
            // The count just before a part that ends here and passes. Adding modulo keeps it from going negative.
            int need = (count - k + modulo) % modulo;
            auto it = seen.find(need);
            int found = it != seen.end() ? it->second : 0;
            answer += found;
            seen[count]++;
        }
        return answer;
    }
};
