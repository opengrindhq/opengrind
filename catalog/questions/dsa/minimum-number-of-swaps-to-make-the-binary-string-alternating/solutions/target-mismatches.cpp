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
            char other = (first == '0') ? '1' : '0';
            string target(n, first);
            for (int i = 1; i < n; i += 2) target[i] = other;
            int targetOnes = count(target.begin(), target.end(), '1');
            int misplacedOnes = 0;
            // A swap never changes how many ones there are, so this form is out of reach.
            if (targetOnes != ones) continue;
            // Every misplaced one trades with its own misplaced zero, so counting the ones is enough.
            for (int i = 0; i < n; i++) {
                if (s[i] == '1' && target[i] == '0') misplacedOnes++;
            }
            if (best < 0 || misplacedOnes < best) best = misplacedOnes;
        }
        return best;
    }
};
