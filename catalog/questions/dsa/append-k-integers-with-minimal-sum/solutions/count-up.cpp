#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimalKSum(vector<int>& nums, int k) {
        unordered_set<int> listed(nums.begin(), nums.end());
        long long total = 0;
        int candidate = 1;
        while (k > 0) {
            if (!listed.count(candidate)) {
                total += candidate;
                k--;
            }
            candidate++;
        }
        return total;
    }
};
