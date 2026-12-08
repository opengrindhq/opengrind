#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numSplits(string s) {
        int n = s.size();
        // right[i] is the number of different letters in s[i:], kept as a bit mask of the letters seen.
        vector<int> right(n + 1, 0);
        int seen = 0;
        for (int i = n - 1; i >= 0; i--) {
            seen |= 1 << (s[i] - 'a');
            right[i] = countBits(seen);
        }
        int left = 0, good = 0;
        for (int i = 0; i + 1 < n; i++) {
            left |= 1 << (s[i] - 'a');
            if (countBits(left) == right[i + 1]) good++;
        }
        return good;
    }

private:
    static int countBits(int mask) {
        int c = 0;
        while (mask) {
            mask &= mask - 1;
            c++;
        }
        return c;
    }
};
