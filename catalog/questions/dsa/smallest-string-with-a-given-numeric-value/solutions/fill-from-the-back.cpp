#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string getSmallestString(int n, int k) {
        // Every letter is at least 'a', worth 1, so only k - n points are spare.
        string letters(n, 'a');
        int spare = k - n;
        for (int i = n - 1; i >= 0; i--) {
            int add = min(25, spare);
            letters[i] = char('a' + add);
            spare -= add;
        }
        return letters;
    }
};
