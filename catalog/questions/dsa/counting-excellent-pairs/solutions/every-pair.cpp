#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    long long countExcellentPairs(vector<int>& nums, int k) {
        set<int> distinct(nums.begin(), nums.end());
        vector<int> values(distinct.begin(), distinct.end());
        long long total = 0;
        for (size_t i = 0; i < values.size(); i++) {
            for (size_t j = 0; j < values.size(); j++) {
                int a = values[i];
                int b = values[j];
                int either = a | b;
                int both = a & b;
                int eitherOnes = __builtin_popcount(either);
                int bothOnes = __builtin_popcount(both);
                int score = eitherOnes + bothOnes;
                if (score >= k) {
                    total++;
                }
            }
        }
        return total;
    }
};
