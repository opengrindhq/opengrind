#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numberOfPairs(vector<int>& nums) {
        vector<int> counts(101, 0);
        for (int value : nums) {
            int count = counts[value] + 1;
            counts[value] = count;
        }
        int pairs = 0, leftover = 0;
        for (int count : counts) {
            pairs += count / 2;
            leftover += count % 2;
        }
        return {pairs, leftover};
    }
};
