#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minElements(vector<int>& nums, int limit, int goal) {
        long long total = 0;
        for (int x : nums) total += x;
        long long gap = llabs(goal - total);
        // Dividing counts only full steps of `limit`. The spare fills up a last step that is only partly used.
        long long spare = limit - 1;
        long long padded = gap + spare;
        long long count = padded / limit;
        return (int)count;
    }
};
