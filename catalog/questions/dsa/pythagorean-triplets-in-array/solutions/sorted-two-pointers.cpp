#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findTriplets(vector<int>& nums) {
        set<int> distinct(nums.begin(), nums.end());
        vector<int> vals(distinct.begin(), distinct.end());
        vector<long long> squares;
        for (int v : vals) squares.push_back((long long)v * v);
        vector<vector<int>> result;
        for (int k = 0; k < (int)vals.size(); k++) {
            int c = vals[k];
            long long c2 = squares[k];
            int i = 0, j = k - 1;
            while (i < j) {
                int a = vals[i], b = vals[j];
                long long s = squares[i] + squares[j];
                if (s == c2) {
                    result.push_back({a, b, c});
                    i++;
                    j--;
                } else if (s < c2) {
                    i++;
                } else {
                    j--;
                }
            }
        }
        return result;
    }
};
