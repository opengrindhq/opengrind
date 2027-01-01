#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countWithPrimeFactors(vector<int>& lows, vector<int>& highs, vector<int>& counts) {
        int limit = *max_element(highs.begin(), highs.end());
        vector<int> distinct(limit + 1, 0);
        for (int p = 2; p <= limit; p++) {
            int hits = distinct[p];  // how many smaller primes divide p
            if (hits == 0) {
                for (int m = p; m <= limit; m += p) distinct[m]++;
            }
        }
        vector<int> answer;
        for (size_t i = 0; i < lows.size(); i++) {
            int matches = 0;
            for (int x = lows[i]; x <= highs[i]; x++) {
                if (distinct[x] == counts[i]) matches++;
            }
            answer.push_back(matches);
        }
        return answer;
    }
};
