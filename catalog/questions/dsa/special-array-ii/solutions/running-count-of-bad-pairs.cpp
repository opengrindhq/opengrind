#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> isArraySpecial(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        // badSoFar[i] counts the neighbouring pairs, up to index i, whose two numbers share a parity.
        vector<int> badSoFar(n, 0);
        for (int i = 1; i < n; i++) {
            bool sameParity = (nums[i] - nums[i - 1]) % 2 == 0;
            badSoFar[i] = badSoFar[i - 1] + (sameParity ? 1 : 0);
        }
        vector<bool> result;
        result.reserve(queries.size());
        for (const vector<int>& query : queries) {
            result.push_back(badSoFar[query[1]] == badSoFar[query[0]]);
        }
        return result;
    }
};
