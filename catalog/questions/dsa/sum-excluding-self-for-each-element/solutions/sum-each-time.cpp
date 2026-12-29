#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> sumExcludingSelf(vector<long long>& arr) {
        int n = arr.size();
        vector<long long> out;
        out.reserve(n);
        for (int i = 0; i < n; i++) {
            long long others = 0;
            for (int j = 0; j < n; j++) {
                if (j != i) others += arr[j];
            }
            out.push_back(others);
        }
        return out;
    }
};
