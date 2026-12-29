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
            for (int i = 0; i < k; i++) {
                for (int j = i + 1; j < k; j++) {
                    if (squares[i] + squares[j] == c2) {
                        result.push_back({vals[i], vals[j], c});
                    }
                }
            }
        }
        return result;
    }
};
