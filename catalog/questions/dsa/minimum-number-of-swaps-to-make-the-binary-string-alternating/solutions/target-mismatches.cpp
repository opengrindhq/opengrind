#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minSwaps(string s) {
        int n = s.size();
        int ones = count(s.begin(), s.end(), '1');
        int best = -1;
        for (char first : string("01")) {
            // The alternating string of this length that starts with `first`.
            string target(n, '0');
            for (int i = 0; i < n; i++) {
                if (i % 2 == 0) {
                    target[i] = first;
                } else {
                    target[i] = (first == '0') ? '1' : '0';
                }
            }
            if (count(target.begin(), target.end(), '1') != ones) continue;
            // A swap can fix a one that sits on a zero spot and a zero on a one spot together.
            int misplacedOnes = 0;
            for (int i = 0; i < n; i++) {
                if (s[i] == '1' && target[i] == '0') misplacedOnes++;
            }
            if (best < 0 || misplacedOnes < best) best = misplacedOnes;
        }
        return best;
    }
};
