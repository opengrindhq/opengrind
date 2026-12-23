#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSubarrays(vector<int>& nums, int k) {
        vector<int> seen(nums.size() + 1, 0);  // seen[c]: how many times the running odd count has been c
        seen[0] = 1;  // the count before the first number
        int odd = 0;
        int count = 0;
        for (int x : nums) {
            odd += x % 2;
            int need = odd - k;  // the odd count just before a nice piece that ends here
            int found = need >= 0 ? seen[need] : 0;
            count += found;
            seen[odd]++;
        }
        return count;
    }
};
