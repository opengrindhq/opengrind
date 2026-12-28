#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countAtLeast(int n, vector<vector<int>>& ranges, vector<int>& queries) {
        vector<int> coins(n, 0);
        for (auto& r : ranges) {
            int left = r[0], right = r[1];
            for (int box = left; box <= right; box++) {
                coins[box]++;
            }
        }
        vector<int> out;
        for (int x : queries) {
            int count = 0;
            for (int held : coins) {
                if (held >= x) {
                    count++;
                }
            }
            out.push_back(count);
        }
        return out;
    }
};
