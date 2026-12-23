#include <vector>
using namespace std;

class Solution {
public:
    vector<int> majorityElement(vector<int>& nums) {
        int n = nums.size();
        bool hasFirst = false, hasSecond = false; // false until the place is first filled
        int first = 0, second = 0, firstVotes = 0, secondVotes = 0;
        for (int value : nums) {
            // Look for a match before filling an empty place, so no value takes both.
            if (hasFirst && value == first) {
                firstVotes++;
            } else if (hasSecond && value == second) {
                secondVotes++;
            } else if (firstVotes == 0) {
                first = value; hasFirst = true; firstVotes = 1;
            } else if (secondVotes == 0) {
                second = value; hasSecond = true; secondVotes = 1;
            } else {
                // Three different values leave together: this one and a copy of each candidate.
                firstVotes--;
                secondVotes--;
            }
        }
        vector<int> result;
        auto keepIfEnough = [&](bool has, int candidate) {
            if (!has) return;
            int count = 0;
            for (int value : nums) if (value == candidate) count++;
            int tripled = 3 * count;
            if (tripled > n) result.push_back(candidate);
        };
        keepIfEnough(hasFirst, first);
        keepIfEnough(hasSecond, second);
        return result;
    }
};
