#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countOverlappingPairs(vector<int>& start, vector<int>& end) {
        int n = start.size();
        long long count = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int laterStart = max(start[i], start[j]);
                int earlierEnd = min(end[i], end[j]);
                if (laterStart <= earlierEnd) count++;
            }
        }
        return count;
    }
};
