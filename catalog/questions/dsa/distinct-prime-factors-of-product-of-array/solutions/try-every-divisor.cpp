#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctPrimeFactors(vector<int>& nums) {
        set<int> primes;
        for (int value : nums) {
            int left = value;
            vector<int> pieces;
            int divisor = 2;
            while (left > 1) {
                if (left % divisor == 0) {
                    pieces.push_back(divisor);
                    left /= divisor;
                } else {
                    divisor++;
                }
            }
            primes.insert(pieces.begin(), pieces.end());
        }
        return (int)primes.size();
    }
};
