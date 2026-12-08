#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> fibonacciSeries(int n) {
        vector<long long> result;
        long long a = 0, b = 1;
        for (int i = 0; i < n; i++) {
            result.push_back(a);
            long long next = a + b;
            a = b;
            b = next;
        }
        return result;
    }
};
