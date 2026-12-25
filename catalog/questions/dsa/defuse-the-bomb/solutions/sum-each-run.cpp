#include <vector>
using namespace std;

class Solution {
public:
    vector<int> decrypt(vector<int>& code, int k) {
        int n = code.size();
        vector<int> result;
        for (int i = 0; i < n; i++) {
            int total = 0;
            if (k > 0) {
                for (int j = 1; j <= k; j++) total += code[(i + j) % n];
            } else {
                // Add n first, so the position never goes below zero.
                for (int j = 1; j <= -k; j++) total += code[(i - j + n) % n];
            }
            result.push_back(total);
        }
        return result;
    }
};
