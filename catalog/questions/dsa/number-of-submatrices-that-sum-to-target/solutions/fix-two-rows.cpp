#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numSubmatrixSumTarget(vector<vector<int>>& matrix, int target) {
        int rows = matrix.size(), cols = matrix[0].size();
        long long count = 0;
        for (int top = 0; top < rows; top++) {
            vector<long long> columnSums(cols, 0);
            for (int bottom = top; bottom < rows; bottom++) {
                for (int c = 0; c < cols; c++) columnSums[c] += matrix[bottom][c];
                unordered_map<long long, long long> seen;
                seen[0] = 1;
                long long running = 0;
                for (long long total : columnSums) {
                    running += total;
                    auto it = seen.find(running - target);
                    if (it != seen.end()) count += it->second;
                    seen[running]++;
                }
            }
        }
        return (int)count;
    }
};
