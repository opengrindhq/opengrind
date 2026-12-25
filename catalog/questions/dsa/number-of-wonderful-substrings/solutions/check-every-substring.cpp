#include <string>
using namespace std;

class Solution {
public:
    long long wonderfulSubstrings(string word) {
        long long count = 0;
        int n = word.size();
        for (int start = 0; start < n; start++) {
            int odd = 0;  // one bit per letter: 1 when its count in the substring is odd
            for (int end = start; end < n; end++) {
                odd ^= 1 << (word[end] - 'a');
                // Removing the lowest 1 leaves nothing when at most one letter is odd.
                if ((odd & (odd - 1)) == 0) {
                    count++;
                }
            }
        }
        return count;
    }
};
