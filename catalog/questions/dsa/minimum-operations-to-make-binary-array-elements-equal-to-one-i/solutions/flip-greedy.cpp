#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        vector<int> bits(nums);
        int lastStart = (int)bits.size() - 3;
        int count = 0;
        for (int i = 0; i <= lastStart; i++) {
            if (bits[i] == 0) {
                // Every earlier window is decided, so only the one starting at i can fix entry i.
                for (int j = i; j < i + 3; j++) bits[j] ^= 1;
                count++;
            }
        }
        for (int x : bits) {
            if (x == 0) return -1;
        }
        return count;
    }
};
