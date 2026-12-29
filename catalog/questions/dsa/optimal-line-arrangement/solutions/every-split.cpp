#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& lengths, int k, int m) {
        int n = lengths.size();
        // best[i] is the best score for the first i words, the ones before word i.
        vector<int> best(n + 1, INT_MIN);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            int width = -1;  // the first word added brings no blank with it
            for (int start = end - 1; start >= 0; start--) {
                width += lengths[start] + 1;  // one more word at the front, and a blank
                int spare = k - width;
                if (spare < 0) break;  // more words only make the row wider
                int points = spare <= m ? 1 : -1;
                int total = best[start] + points;
                if (total > best[end]) best[end] = total;
            }
        }
        return best[n];
    }
};
