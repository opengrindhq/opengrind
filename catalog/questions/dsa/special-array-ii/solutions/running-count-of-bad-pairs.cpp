#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> isArraySpecial(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        // badSoFar[i] counts the neighbouring pairs, ending at index i or before it, whose two numbers share a parity.
        vector<int> badSoFar(n, 0);
        for (int i = 1; i < n; i++) {
            int prev = nums[i - 1];
            int cur = nums[i];
            bool sameParity = (cur - prev) % 2 == 0;
            int adds = sameParity ? 1 : 0;
            badSoFar[i] = badSoFar[i - 1] + adds;
        }
        vector<bool> answers;
        answers.reserve(queries.size());
        for (const vector<int>& query : queries) {
            int left = query[0], right = query[1];
            // The pair ending at left starts outside the range, so taking away the count at left is right.
            int upToRight = badSoFar[right];
            int upToLeft = badSoFar[left];
            int badInside = upToRight - upToLeft;
            answers.push_back(badInside == 0);
        }
        return answers;
    }
};
