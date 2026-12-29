#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int uniqueXorTriplets(vector<int>& nums) {
        int n = nums.size();
        unordered_set<int> seen;
        for (int i = 0; i < n; i++) {
            for (int j = i; j < n; j++) {
                int pair = nums[i] ^ nums[j];
                for (int k = j; k < n; k++) {
                    int found = pair ^ nums[k];
                    seen.insert(found);
                }
            }
        }
        return seen.size();
    }
};
