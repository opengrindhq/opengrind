#include <string>
using namespace std;

class Solution {
public:
    int countPalindromesFrom(string s, int start, int minLen) {
        int n = s.size();
        int first = start - 1;
        int count = 0;
        for (int last = first + minLen - 1; last < n; last++) {
            // Compare the two ends, then the next pair in, until a pair differs or the middle is reached.
            int low = first, high = last;
            while (low < high && s[low] == s[high]) {
                low++;
                high--;
            }
            if (low >= high) count++;
        }
        return count;
    }
};
