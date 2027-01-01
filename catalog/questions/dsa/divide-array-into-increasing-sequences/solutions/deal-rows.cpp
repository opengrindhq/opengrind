#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string divideIntoIncreasing(vector<int>& nums, int k) {
        int n = nums.size();
        int groups = 1;
        while ((long long)groups * k <= n) {
            vector<vector<int>> rows(groups);
            bool fits = true;
            for (int i = 0; i < n; i++) {
                int x = nums[i];
                int row = i % groups;  // deal the numbers to the rows in turn
                if (!rows[row].empty() && rows[row].back() >= x) {
                    fits = false;  // this row would stop going up
                    break;
                }
                rows[row].push_back(x);
            }
            if (fits) return "YES";
            groups++;
        }
        return "NO";
    }
};
