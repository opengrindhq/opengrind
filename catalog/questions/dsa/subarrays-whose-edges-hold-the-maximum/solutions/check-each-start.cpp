#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfSubarrays(vector<int>& nums) {
        long long total = 0;
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            int first = nums[i];
            int largest = first;
            for (int j = i; j < n; j++) {
                int last = nums[j];
                largest = max(largest, last);
                bool counts = first == largest && last == largest;
                if (counts) {
                    total++;
                }
            }
        }
        return total;
    }
};
