#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSubstrings(string s) {
        int n = s.size();
        vector<long long> zerosAt;
        for (int i = 0; i < n; i++) {
            if (s[i] == '0') zerosAt.push_back(i);
        }
        int m = zerosAt.size();
        zerosAt.push_back(n);  // sentinel, so the zero after the last one is always there
        long long total = 0;
        int zerosBefore = 0;  // index in zerosAt of the first zero at or after the start
        for (int start = 0; start < n; start++) {
            int k = zerosBefore;
            total += zerosAt[k] - start;  // substrings with no zeros always count
            for (int z = 1; k + z - 1 < m; z++) {
                // With z zeros, the substring needs at least z * z ones, so its end is at least this far on.
                long long need = (long long)start + (long long)z * z + z - 1;
                if (need > n - 1) break;
                long long lo = max(zerosAt[k + z - 1], need);
                long long hi = zerosAt[k + z] - 1;
                if (lo <= hi) total += hi - lo + 1;
            }
            if (s[start] == '0') zerosBefore++;
        }
        return (int)total;
    }
};
