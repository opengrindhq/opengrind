#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int createSortedArray(vector<int>& instructions) {
        const long long MOD = 1000000007LL;
        int size = *max_element(instructions.begin(), instructions.end());
        vector<long long> tree(size + 1, 0);
        long long cost = 0;
        for (int seen = 0; seen < (int)instructions.size(); seen++) {
            int value = instructions[seen];
            long long less = 0;
            for (int i = value - 1; i > 0; i -= i & -i) {
                less += tree[i];
            }
            long long atMost = 0;
            for (int i = value; i > 0; i -= i & -i) {
                atMost += tree[i];
            }
            long long greater = seen - atMost;
            cost = (cost + min(less, greater)) % MOD;
            for (int i = value; i <= size; i += i & -i) {
                tree[i]++;
            }
        }
        return (int)cost;
    }
};
