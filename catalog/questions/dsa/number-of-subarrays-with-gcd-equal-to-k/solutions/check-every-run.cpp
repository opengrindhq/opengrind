#include <vector>
using namespace std;

class Solution {
public:
    int countSubarraysWithGcd(vector<int>& nums, int k) {
        int n = nums.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            int g = 0;
            for (int j = i; j < n; j++) {
                g = gcdOf(g, nums[j]);
                if (g == k) {
                    total++;
                }
            }
        }
        return total;
    }

private:
    static int gcdOf(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
};
