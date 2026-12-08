#include <vector>
using namespace std;

class Solution {
public:
    int maxStickLength(vector<int>& lengths) {
        int best = 0;
        for (int x : lengths) {
            int a = best, b = x;
            while (b) {
                int t = a % b;
                a = b;
                b = t;
            }
            best = a;
        }
        return best;
    }
};
