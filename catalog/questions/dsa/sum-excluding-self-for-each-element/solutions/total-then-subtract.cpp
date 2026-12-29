#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> sumExcludingSelf(vector<long long>& arr) {
        int n = arr.size();
        long long total = 0;
        for (int i = 0; i < n; i++) total += arr[i];
        vector<long long> out;
        out.reserve(n);
        for (int i = 0; i < n; i++) {
            long long others = total - arr[i];
            out.push_back(others);
        }
        return out;
    }
};
