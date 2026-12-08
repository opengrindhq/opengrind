#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualSum(vector<int>& stack1, vector<int>& stack2, vector<int>& stack3) {
        vector<int>* stacks[3] = {&stack1, &stack2, &stack3};
        long long sums[3] = {0, 0, 0};
        int tops[3];
        for (int i = 0; i < 3; i++) {
            for (int v : *stacks[i]) sums[i] += v;
            tops[i] = (int)stacks[i]->size() - 1;
        }
        while (sums[0] != sums[1] || sums[1] != sums[2]) {
            int k = 0;
            for (int i = 1; i < 3; i++) if (sums[i] > sums[k]) k = i;
            sums[k] -= (*stacks[k])[tops[k]];
            tops[k]--;
        }
        return (int)sums[0];
    }
};
