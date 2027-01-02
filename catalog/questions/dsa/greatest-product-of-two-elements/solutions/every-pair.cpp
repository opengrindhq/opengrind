#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int greatestProductPair(vector<int>& arr) {
        unordered_set<long long> values(arr.begin(), arr.end());
        long long best = -1;
        for (size_t i = 0; i + 1 < arr.size(); i++) {
            for (size_t j = i + 1; j < arr.size(); j++) {
                long long product = (long long)arr[i] * arr[j];  // can pass the 32-bit limit
                if (product > best && values.count(product)) best = product;
            }
        }
        return (int)best;
    }
};
