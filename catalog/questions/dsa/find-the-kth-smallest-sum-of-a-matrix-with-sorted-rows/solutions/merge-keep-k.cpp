#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kthSmallest(vector<vector<int>>& mat, int k) {
        vector<int> sums = {0};
        for (auto& row : mat) {
            vector<int> next;
            next.reserve(sums.size() * row.size());
            for (int s : sums)
                for (int x : row) next.push_back(s + x);
            sort(next.begin(), next.end());
            if ((int)next.size() > k) next.resize(k);  // only the k smallest so far can matter
            sums = next;
        }
        return sums[k - 1];
    }
};
