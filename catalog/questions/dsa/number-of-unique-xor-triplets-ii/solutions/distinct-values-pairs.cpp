#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int countUniqueXorTriplets(vector<int>& nums) {
        set<int> values(nums.begin(), nums.end());
        vector<bool> pairs(2048, false);  // values up to 1500 fit in 11 bits, so every XOR is below 2048
        for (int a : values)
            for (int b : values)
                pairs[a ^ b] = true;
        vector<bool> results(2048, false);
        for (int p = 0; p < 2048; p++)
            if (pairs[p])
                for (int c : values)
                    results[p ^ c] = true;
        int count = 0;
        for (bool r : results)
            if (r) count++;
        return count;
    }
};
