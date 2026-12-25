#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countBadPairs(vector<int>& nums) {
        long long n = nums.size();
        long long total = n * (n - 1) / 2;
        unordered_map<int, int> seen;  // how many earlier positions had each key
        long long good = 0;
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            int key = value - i;
            int before = seen[key];
            good += before;
            seen[key] = before + 1;
        }
        return total - good;
    }
};
