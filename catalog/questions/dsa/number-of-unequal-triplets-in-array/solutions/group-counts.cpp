#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int unequalTriplets(vector<int>& nums) {
        unordered_map<int, int> count;
        for (int value : nums) {
            int size = count[value] + 1;
            count[value] = size;
        }
        long long one = 0, two = 0, three = 0;
        for (auto& entry : count) {
            int c = entry.second;
            // Update the largest first so each value is used at most once.
            long long newTriples = two * c;
            three += newTriples;
            long long newPairs = one * c;
            two += newPairs;
            one += c;
        }
        return (int)three;
    }
};
