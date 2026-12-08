#include <vector>
using namespace std;

class Solution {
public:
    vector<int> majorityElement(vector<int>& nums) {
        bool hasFirst = false, hasSecond = false;
        int first = 0, second = 0, firstVotes = 0, secondVotes = 0;
        for (int v : nums) {
            if (hasFirst && v == first) {
                firstVotes++;
            } else if (hasSecond && v == second) {
                secondVotes++;
            } else if (firstVotes == 0) {
                first = v; hasFirst = true; firstVotes = 1;
            } else if (secondVotes == 0) {
                second = v; hasSecond = true; secondVotes = 1;
            } else {
                firstVotes--;
                secondVotes--;
            }
        }
        int n = nums.size();
        vector<int> result;
        auto keep = [&](bool has, int c) {
            if (!has) return;
            int count = 0;
            for (int v : nums) if (v == c) count++;
            if (3 * count > n) result.push_back(c);
        };
        keep(hasFirst, first);
        keep(hasSecond, second);
        return result;
    }
};
