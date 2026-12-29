#include <vector>
using namespace std;

class Solution {
public:
    int destroyTargets(vector<int>& nums, int space) {
        int bestSeed = nums[0];
        int bestCount = 0;
        for (int seed : nums) {
            int count = 0;
            for (int v : nums) {
                // The machine only moves up, and only by whole steps.
                if (v >= seed && (v - seed) % space == 0) count++;
            }
            if (count > bestCount || (count == bestCount && seed < bestSeed)) {
                bestSeed = seed;
                bestCount = count;
            }
        }
        return bestSeed;
    }
};
