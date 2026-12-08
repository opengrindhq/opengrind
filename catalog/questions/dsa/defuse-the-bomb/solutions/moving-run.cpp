#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> decrypt(vector<int>& code, int k) {
        int n = code.size();
        vector<int> result(n, 0);
        if (k == 0) return result;
        int size = abs(k);
        // The first run: the k entries after position 0, or the |k| entries before it.
        int start = k > 0 ? 1 : n + k;
        int total = 0;
        for (int j = 0; j < size; j++) total += code[(start + j) % n];
        for (int i = 0; i < n; i++) {
            result[i] = total;
            // Slide the run one step: the entry at its left end leaves, and the entry after its right end joins.
            total += code[(start + size) % n] - code[start % n];
            start++;
        }
        return result;
    }
};
