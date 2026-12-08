#include <vector>
using namespace std;

class Solution {
public:
    bool canArrange(vector<int>& arr, int k) {
        vector<int> count(k, 0);
        for (int x : arr) {
            count[((x % k) + k) % k]++;
        }
        for (int r = 0; r < k; r++) {
            int partner = (k - r) % k;
            if (partner == r) {
                // This group can only pair with itself, so it must split evenly.
                if (count[r] % 2 != 0) return false;
            } else if (count[r] != count[partner]) {
                return false;
            }
        }
        return true;
    }
};
