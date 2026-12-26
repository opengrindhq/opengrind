#include <vector>
using namespace std;

class Solution {
public:
    bool doesValidArrayExist(vector<int>& derived) {
        // Suppose the first bit of the original is 0. total is always the bit the walk has reached.
        int total = 0;
        for (int entry : derived) total ^= entry;
        // The closing entry leads back to the first bit, so the walk must end on 0 again.
        return total == 0;
    }
};
