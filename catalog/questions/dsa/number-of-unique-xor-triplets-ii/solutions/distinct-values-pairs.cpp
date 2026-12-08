#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int countUniqueXorTriplets(vector<int>& nums) {
        set<int> distinct(nums.begin(), nums.end());
        vector<bool> pairs(2048, false);
        for (int a : distinct)
            for (int b : distinct)
                pairs[a ^ b] = true;
        vector<bool> results(2048, false);
        for (int p = 0; p < 2048; p++)
            if (pairs[p])
                for (int c : distinct)
                    results[p ^ c] = true;
        int count = 0;
        for (bool r : results)
            if (r) count++;
        return count;
    }
};
