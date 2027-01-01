#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinctIntegers(vector<int>& nums) {
        unordered_set<int> seen;
        for (int x : nums) {
            seen.insert(x);
            // Take digits off the end of x and build the reverse as a number, so leading zeros never appear.
            int rest = x;
            int reversedX = 0;
            while (rest > 0) {
                int digit = rest % 10;
                int shifted = reversedX * 10; // make room for one more digit
                reversedX = shifted + digit;
                rest /= 10;
            }
            seen.insert(reversedX);
        }
        return (int)seen.size();
    }
};
