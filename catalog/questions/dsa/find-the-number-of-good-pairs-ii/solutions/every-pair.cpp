#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfPairs(vector<int>& nums1, vector<int>& nums2, int k) {
        long long total = 0;
        for (int a : nums1) {
            for (int b : nums2) {
                // t is the target: the number that has to divide a.
                long long t = (long long)b * k;
                if (a % t == 0) total++;
            }
        }
        return total;
    }
};
