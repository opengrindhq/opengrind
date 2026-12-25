#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minIncrementForUnique(vector<int>& nums) {
        unordered_set<int> taken;
        long long moves = 0;
        for (int x : nums) {
            int slot = x;
            while (taken.count(slot)) {
                slot++;
            }
            taken.insert(slot);
            int distance = slot - x;
            moves += distance;
        }
        return (int)moves;
    }
};
