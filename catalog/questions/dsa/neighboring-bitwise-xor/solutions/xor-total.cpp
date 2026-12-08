#include <vector>
using namespace std;

class Solution {
public:
    bool doesValidArrayExist(vector<int>& derived) {
        int total = 0;
        for (int bit : derived) total ^= bit;
        // Every bit of the original is used twice around the ring, so a valid derived array XORs to 0.
        return total == 0;
    }
};
