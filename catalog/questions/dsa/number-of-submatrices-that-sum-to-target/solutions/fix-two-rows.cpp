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
                seen[0] = 1;  // running total -> times it came up; 0 is the empty start
                long long running = 0;
                for (int right = 0; right < cols; right++) {
                    running += columnSums[right];
                    long long need = running - target;
                    auto it = seen.find(need);
                    long long found = it == seen.end() ? 0 : it->second;
                    count += found;
                    seen[running]++;
                }
            }
        }
        return (int)count;
    }
};
