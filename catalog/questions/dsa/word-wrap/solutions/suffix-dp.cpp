#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int wordWrap(vector<string>& words, int width) {
        int n = words.size();
        // best[i] is the least cost for the words from i to the end. -1 means not filled yet.
        vector<int> best(n + 1, -1);
        best[n] = 0;
        for (int start = n - 1; start >= 0; start--) {
            int used = 0;  // the line's length so far
            for (int end = start; end < n; end++) {
                if (end > start) used++;  // the space before this word
                used += (int)words[end].size();
                int spare = width - used;
                if (spare < 0) break;  // adding more words only makes the line longer
                int cost = spare * spare * spare;
                int tail = end + 1;
                int after = best[tail];
                int total = cost + after;
                if (best[start] < 0 || total < best[start]) best[start] = total;
            }
        }
        return best[0];
    }
};
