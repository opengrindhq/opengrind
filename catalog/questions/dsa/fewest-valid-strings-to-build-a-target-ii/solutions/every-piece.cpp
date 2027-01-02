#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minValidStrings(vector<string>& words, string target) {
        int n = (int)target.size();
        // best[j]: fewest pieces that spell the first j letters of the target, or -1.
        vector<int> best(n + 1, -1);
        best[0] = 0;
        for (int i = 0; i < n; i++) {
            int reach = 0;  // the longest valid piece that starts at position i
            if (best[i] >= 0) {
                for (const string& word : words) {
                    int size = 0;
                    while (size < (int)word.size() && i + size < n && word[size] == target[i + size]) size++;
                    reach = max(reach, size);
                }
            }
            int end = i + reach;
            int count = best[i] + 1;
            // Every shorter piece from i is valid too, so a piece can end at any of these positions.
            for (int j = i + 1; j <= end; j++) {
                if (best[j] < 0 || count < best[j]) best[j] = count;
            }
        }
        return best[n];
    }
};
