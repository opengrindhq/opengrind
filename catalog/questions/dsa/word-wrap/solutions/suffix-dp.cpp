#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int wordWrap(vector<string>& words, int width) {
        int n = words.size();
        // best[i] is the least cost for the words from i to the end.
        vector<long long> best(n + 1, 0);
        for (int start = n - 1; start >= 0; start--) {
            long long bestHere = -1;
            int used = -1;
            for (int end = start; end < n; end++) {
                used += (int)words[end].size() + 1;
                if (used > width) break;
                long long spare = width - used;
                long long cost = spare * spare * spare;
                long long candidate = cost + best[end + 1];
                if (bestHere < 0 || candidate < bestHere) bestHere = candidate;
            }
            best[start] = bestHere;
        }
        return (int)best[0];
    }
};
