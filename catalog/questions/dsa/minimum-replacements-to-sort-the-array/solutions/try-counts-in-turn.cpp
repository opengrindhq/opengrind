#include <vector>
using namespace std;

class Solution {
public:
    long long minimumReplacement(vector<int>& nums) {
        long long ops = 0;
        long long limit = nums.back();
        for (int i = (int)nums.size() - 2; i >= 0; i--) {
            long long x = nums[i];
            if (x <= limit) {
                limit = x;
            } else {
                long long parts = 1;
                long long largest = x;
                while (largest > limit) {
                    parts++;
                    // Cut x evenly: its largest piece is x / parts, rounded up.
                    largest = (x + parts - 1) / parts;
                }
                long long cuts = parts - 1;
                ops += cuts;
                long long smallest = x / parts;
                limit = smallest;
            }
        }
        return ops;
    }
};
