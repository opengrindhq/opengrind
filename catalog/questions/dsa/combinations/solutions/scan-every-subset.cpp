#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> combine(int n, int k) {
        vector<vector<int>> result;
        for (int mask = 0; mask < (1 << n); mask++) {
            // bits[i] is '1' when this subset holds the number i + 1.
            string bits(n, '0');
            int size = 0;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    bits[i] = '1';
                    size++;
                }
            }
            if (size == k) {
                vector<int> chosen;
                for (int i = 0; i < n; i++) {
                    if (bits[i] == '1') chosen.push_back(i + 1);
                }
                result.push_back(chosen);
            }
        }
        return result;
    }
};
