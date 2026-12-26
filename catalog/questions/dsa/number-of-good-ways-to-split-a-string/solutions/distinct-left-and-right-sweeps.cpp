#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numSplits(string s) {
        int n = s.size();
        // right[j] is the number of different letters in s[j..n-1]. seen and left are sets kept as bit masks, one bit a letter.
        vector<int> right(n + 1, 0);
        int seen = 0;
        for (int j = n - 1; j >= 0; j--) {
            seen |= 1 << (s[j] - 'a');
            right[j] = countBits(seen);
        }
        int left = 0, good = 0;
        for (int i = 0; i + 1 < n; i++) {
            left |= 1 << (s[i] - 'a');
            // The cut after position i leaves s[0..i] on the left and s[i+1..n-1] on the right.
            int leftCount = countBits(left);
            int rightCount = right[i + 1];
            if (leftCount == rightCount) good++;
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
