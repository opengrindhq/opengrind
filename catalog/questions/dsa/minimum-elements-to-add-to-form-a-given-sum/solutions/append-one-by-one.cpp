#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minElements(vector<int>& nums, int limit, int goal) {
        long long total = 0;
        for (int x : nums) total += x;
        int count = 0;
        while (total != goal) {
            long long missing = goal - total;
            // Append what is missing, or as much of it as the limit allows.
            long long value = max<long long>(-limit, min<long long>(limit, missing));
            total += value;
            count++;
        }
        return count;
    }
};
