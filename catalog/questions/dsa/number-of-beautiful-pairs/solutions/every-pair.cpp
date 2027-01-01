#include <vector>
using namespace std;

class Solution {
public:
    int countBeautifulPairs(vector<int>& nums) {
        int total = 0;
        int n = nums.size();
        for (int i = 0; i < n - 1; i++) {
            int leading = nums[i];
            while (leading >= 10) leading /= 10;
            for (int j = i + 1; j < n; j++) {
                int last = nums[j] % 10;
                int shared = gcdOf(leading, last);
                if (shared == 1) total++;
            }
        }
        return total;
    }

    int gcdOf(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
};
