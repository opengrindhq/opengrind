#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> sumExcludingSelf(vector<long long>& arr) {
        long long total = 0;
        for (long long x : arr) total += x;
        vector<long long> out;
        out.reserve(arr.size());
        for (long long x : arr) out.push_back(total - x);
        return out;
    }
};
