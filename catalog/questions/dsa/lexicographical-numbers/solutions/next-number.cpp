#include <vector>
using namespace std;

class Solution {
public:
    vector<int> lexicalOrder(int n) {
        vector<int> out(n);
        int current = 1;
        for (int i = 0; i < n; i++) {
            out[i] = current;
            if (current * 10 <= n) {
                current *= 10;
            } else {
                // Back up past trailing nines and past the end of n, then step to the next number.
                while (current % 10 == 9 || current >= n) current /= 10;
                current++;
            }
        }
        return out;
    }
};
