#include <vector>
#include <numeric>
using namespace std;

class Solution {
public:
    int subsequencePairCount(vector<int>& nums) {
        const int MOD = 1000000007;
        int n = nums.size();
        int total = 0;
        // Each position is left out (0), goes to the first side (1) or goes to the second side (2).
        vector<int> choice(n, 0);
        while (true) {
            int first = 0, second = 0;  // the GCD of each side, 0 while the side is empty
            for (int i = 0; i < n; i++) {
                if (choice[i] == 1) first = std::gcd(first, nums[i]);
                if (choice[i] == 2) second = std::gcd(second, nums[i]);
            }
            if (first == second && first > 0) total = (total + 1) % MOD;
            // Move to the next split, as a counter does: the last position changes fastest.
            int i = n - 1;
            while (i >= 0 && choice[i] == 2) choice[i--] = 0;
            if (i < 0) return total;
            choice[i]++;
        }
    }
};
