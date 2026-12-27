#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRepOpt1(string text) {
        string letters = text;
        int n = letters.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            vector<int> runs(n, 0);  // runs[j]: the longest run after swapping positions i and j
            for (int j = i; j < n; j++) {  // j == i leaves the text as it is
                swap(letters[i], letters[j]);
                int length = 0;
                for (int at = 0; at < n; at++) {
                    if (at > 0 && letters[at] == letters[at - 1]) length++;
                    else length = 1;
                    runs[j] = max(runs[j], length);
                }
                swap(letters[i], letters[j]);  // swap back
            }
            int top = *max_element(runs.begin(), runs.end());
            best = max(best, top);
        }
        return best;
    }
};
