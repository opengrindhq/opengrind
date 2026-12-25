#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxPriorityQueuePops(vector<int>& kinds, vector<int>& values) {
        vector<int> pool;
        vector<int> out;
        for (size_t op = 0; op < kinds.size(); op++) {
            if (kinds[op] == 1) {
                pool.push_back(values[op]);
            } else if (pool.empty()) {
                out.push_back(-1);
            } else {
                size_t best = 0;
                for (size_t i = 1; i < pool.size(); i++) {
                    if (pool[i] > pool[best]) best = i;
                }
                out.push_back(pool[best]);
                pool[best] = pool.back();
                pool.pop_back();
            }
        }
        return out;
    }
};
