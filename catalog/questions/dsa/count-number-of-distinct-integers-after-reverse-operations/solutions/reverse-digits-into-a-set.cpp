#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countDistinctIntegers(vector<int>& nums) {
        unordered_set<int> seen;
        for (int x : nums) {
            seen.insert(x);
            int reversed = 0;
            for (int v = x; v > 0; v /= 10) reversed = reversed * 10 + v % 10;
            seen.insert(reversed);
        }
        return (int)seen.size();
    }
};
