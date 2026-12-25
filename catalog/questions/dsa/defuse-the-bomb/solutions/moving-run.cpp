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
        // The first run: the k numbers after position 0, or the |k| numbers before it.
        int start = k > 0 ? 1 : n + k;
        int total = 0;
        for (int j = 0; j < size; j++) total += code[(start + j) % n];
        for (int i = 0; i < n; i++) {
            int first = start % n;
            int last = (start + size - 1) % n;
            result[i] = total;
            // Move the run one position: the number after its last one joins, and its first one leaves.
            int joins = code[(last + 1) % n];
            int leaves = code[first];
            total += joins - leaves;
            start++;
        }
        return result;
    }
};
