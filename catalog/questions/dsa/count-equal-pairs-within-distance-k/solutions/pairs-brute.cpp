#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countEqualPairs(vector<int>& code, int k) {
        long long total = 0;
        int n = (int)code.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < min(n, i + k + 1); j++) {
                if (code[i] == code[j]) {
                    total++;
                }
            }
        }
        return total;
    }
};
