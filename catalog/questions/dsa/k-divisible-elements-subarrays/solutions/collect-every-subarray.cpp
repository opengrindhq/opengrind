#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinct(vector<int>& nums, int k, int p) {
        unordered_set<string> seen;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                string part;  // one byte per value: no value is over 200
                int divisible = 0;
                for (int i = start; i <= end; i++) {
                    int x = nums[i];
                    part.push_back((char) x);
                    if (x % p == 0) divisible++;
                }
                if (divisible <= k) seen.insert(part);
            }
        }
        return seen.size();
    }
};
