#include <vector>
using namespace std;

class Solution {
public:
    int arrayPairSum(vector<int>& nums) {
        vector<int> remaining = nums;
        int total = 0;
        while (!remaining.empty()) {
            size_t first = 0;
            for (size_t i = 1; i < remaining.size(); i++) {
                if (remaining[i] < remaining[first]) first = i;
            }
            int smallest = remaining[first];
            remaining.erase(remaining.begin() + first);
            size_t second = 0;
            for (size_t i = 1; i < remaining.size(); i++) {
                if (remaining[i] < remaining[second]) second = i;
            }
            int partner = remaining[second]; // lost: only smallest counts
            remaining.erase(remaining.begin() + second);
            total += smallest;
        }
        return total;
    }
};
