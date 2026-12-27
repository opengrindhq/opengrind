#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& mat, int k) {
        vector<int> sums = {0};
        for (auto& row : mat) {
            vector<int> merged;
            merged.reserve(sums.size() * row.size());
            for (int s : sums)
                for (int x : row) merged.push_back(s + x);
            sort(merged.begin(), merged.end());
            if ((int)merged.size() > k) merged.resize(k);  // only the k smallest so far can matter
            sums = merged;
        }
        return sums[k - 1];
    }
};
