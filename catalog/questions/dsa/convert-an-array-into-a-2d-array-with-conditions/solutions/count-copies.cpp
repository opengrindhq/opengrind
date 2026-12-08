#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findMatrix(vector<int>& nums) {
        vector<vector<int>> rows;
        unordered_map<int, int> placed;  // value -> copies placed so far
        for (int x : nums) {
            int r = placed[x];
            if (r == (int)rows.size()) rows.push_back({});
            rows[r].push_back(x);
            placed[x] = r + 1;
        }
        return rows;
    }
};
