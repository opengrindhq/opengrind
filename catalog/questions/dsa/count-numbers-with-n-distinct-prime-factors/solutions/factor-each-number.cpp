#include <vector>
using namespace std;

class Solution {
    int distinctPrimes(int x) {
        int count = 0;
        int rest = x;
        for (int d = 2; d * d <= rest; d++) {
            if (rest % d == 0) {
                count++;
                while (rest % d == 0) rest /= d;
            }
        }
        // Nothing up to the square root of what is left divides it, so it is 1 or one last prime.
        if (rest > 1) count++;
        return count;
    }

public:
    vector<int> countWithPrimeFactors(vector<int>& lows, vector<int>& highs, vector<int>& counts) {
        vector<int> answer;
        for (size_t i = 0; i < lows.size(); i++) {
            int matches = 0;
            for (int x = lows[i]; x <= highs[i]; x++) {
                if (distinctPrimes(x) == counts[i]) matches++;
            }
            answer.push_back(matches);
        }
        return answer;
    }
};
