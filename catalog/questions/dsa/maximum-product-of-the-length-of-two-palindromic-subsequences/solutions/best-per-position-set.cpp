#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(string s) {
        int n = s.size();
        int full = (1 << n) - 1;
        // best[mask]: the longest palindrome made only from the positions in mask.
        vector<int> best(1 << n, 0);
        for (int mask = 0; mask <= full; mask++) {
            string letters;
            for (int i = 0; i < n; i++)
                if ((mask >> i) & 1) letters += s[i];
            string backward(letters.rbegin(), letters.rend());
            int length = letters == backward ? letters.size() : 0;
            best[mask] = length;
        }
        // Pass each value on to every larger set that contains it.
        for (int i = 0; i < n; i++) {
            int bit = 1 << i;
            for (int bigger = 0; bigger <= full; bigger++) {
                if (bigger & bit) {
                    int smaller = bigger ^ bit;
                    int longest = max(best[bigger], best[smaller]);
                    best[bigger] = longest;
                }
            }
        }
        // The second palindrome must avoid the first one's positions, so pair each set with what is left.
        int answer = 0;
        for (int first = 0; first <= full; first++) {
            int rest = full ^ first;
            int product = best[first] * best[rest];
            answer = max(answer, product);
        }
        return answer;
    }
};
