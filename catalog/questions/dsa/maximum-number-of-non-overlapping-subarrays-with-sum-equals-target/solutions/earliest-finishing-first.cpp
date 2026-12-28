#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNonOverlapping(vector<int>& nums, int target) {
        unordered_set<long long> seen = {0};
        long long total = 0;
        int count = 0;
        for (int x : nums) {
            total += x;
            long long need = total - target;
            if (seen.count(need)) {
                count++;
                seen.clear();
            }
            seen.insert(total);
        }
        return count;
    }
};
