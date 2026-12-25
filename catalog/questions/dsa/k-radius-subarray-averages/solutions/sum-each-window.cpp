#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getAverages(vector<int>& nums, int k) {
        int n = nums.size();
        int size = 2 * k + 1;
        vector<int> avgs(n, -1);
        // Only centres with k values on each side have an average; the rest stay -1.
        for (int centre = k; centre < n - k; centre++) {
            long long window = 0;  // the total can pass 2^31
            for (int j = centre - k; j <= centre + k; j++) {
                window += nums[j];
            }
            avgs[centre] = (int)(window / size);
        }
        return avgs;
    }
};
