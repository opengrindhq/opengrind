#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numberOfPairs(vector<int>& nums) {
        vector<int> count(101, 0);
        for (int value : nums) {
            count[value]++;
        }
        int pairs = 0, leftover = 0;
        for (int c : count) {
            pairs += c / 2;
            leftover += c % 2;
        }
        return {pairs, leftover};
    }
};
