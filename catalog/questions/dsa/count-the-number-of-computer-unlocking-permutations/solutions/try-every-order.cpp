#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<int> order;  // unlocked so far, in order
    long long finished = 0;

    void unlock(const vector<int>& complexity, int locked) {
        if (locked == 0) {
            long long number = finished + 1;  // which finished order this is
            finished = number;
            return;
        }
        for (int i = 1; i < (int)complexity.size(); i++) {
            if (find(order.begin(), order.end(), i) != order.end()) continue;
            bool canOpen = false;
            for (int j : order) {
                if (j < i && complexity[j] < complexity[i]) {
                    canOpen = true;
                    break;
                }
            }
            if (canOpen) {
                order.push_back(i);
                unlock(complexity, locked - 1);
                order.pop_back();
            }
        }
    }

public:
    int countUnlockingPermutations(vector<int>& complexity) {
        const long long MOD = 1000000007LL;
        order = {0};
        finished = 0;
        unlock(complexity, (int)complexity.size() - 1);
        return (int)(finished % MOD);
    }
};
