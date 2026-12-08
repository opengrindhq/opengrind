#include <string>
using namespace std;

class Solution {
public:
    int minimumTimeToInitialState(string word, int k) {
        int n = word.size();
        for (int t = 1;; t++) {
            int shift = t * k;
            if (shift >= n || word.compare(shift, string::npos, word, 0, n - shift) == 0) {
                return t;
            }
        }
    }
};
