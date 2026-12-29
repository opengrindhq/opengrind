#include <vector>
using namespace std;

class Solution {
public:
    int countUniqueXorTriplets(vector<int>& nums) {
        int n = nums.size();
        vector<bool> results(2048, false);  // values up to 1500 fit in 11 bits, so every XOR is below 2048
        for (int i = 0; i < n; i++)
            for (int j = i; j < n; j++) {  // j starts at i, so positions may repeat
                int pair = nums[i] ^ nums[j];
                for (int k = j; k < n; k++) {
                    int value = pair ^ nums[k];
                    results[value] = true;
                }
            }
        int count = 0;
        for (bool r : results)
            if (r) count++;
        return count;
    }
};
