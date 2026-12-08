#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countOverlappingPairs(vector<int>& start, vector<int>& end) {
        int n = start.size();
        vector<int> starts = start, ends = end;
        sort(starts.begin(), starts.end());
        sort(ends.begin(), ends.end());
        long long gaps = 0;
        int j = 0;
        for (int s : starts) {
            while (j < n && ends[j] < s) j++;
            gaps += j;
        }
        long long total = (long long)n * (n - 1) / 2;
        return total - gaps;
    }
};
