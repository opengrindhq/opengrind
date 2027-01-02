#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualSum(vector<int>& stack1, vector<int>& stack2, vector<int>& stack3) {
        vector<int>* stacks[3] = {&stack1, &stack2, &stack3};
        int sums[3] = {0, 0, 0};  // at most 10^5 * 10^4 = 10^9, which fits
        int tops[3];
        for (int i = 0; i < 3; i++) {
            for (int v : *stacks[i]) sums[i] += v;
            tops[i] = (int)stacks[i]->size() - 1;
        }
        int largest = *max_element(sums, sums + 3), limit = *min_element(sums, sums + 3);
        while (largest > limit) {
            // No shared sum can be above the smallest sum, so the largest stack has to come down.
            int k = (int)(find(sums, sums + 3, largest) - sums);
            int item = (*stacks[k])[tops[k]];
            sums[k] -= item;
            tops[k]--;
            largest = *max_element(sums, sums + 3);
            limit = *min_element(sums, sums + 3);
        }
        return limit;
    }
};
