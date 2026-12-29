#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& values) {
        int g = 0;
        for (int v : values) g = std::gcd(g, v);
        if (g > 1) return 0;
        int n = values.size();
        vector<long long> work(values.begin(), values.end());
        int operations = 0;
        for (int i = 0; i < n; i++) {
            while (work[i] % 2 != 0) {
                int left = min(i, n - 2);  // the last value has no right neighbour
                long long a = work[left], b = work[left + 1];
                long long difference = a - b, total = a + b;
                work[left] = difference;
                work[left + 1] = total;
                operations++;
            }
        }
        return operations;
    }
};
