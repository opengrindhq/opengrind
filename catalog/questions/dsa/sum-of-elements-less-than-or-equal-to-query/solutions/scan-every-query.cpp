#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> sumAtMost(vector<int>& arr, vector<int>& queries) {
        vector<long long> out;
        for (int q : queries) {
            long long total = 0;
            for (int v : arr) {
                if (v <= q) {
                    total += v;
                }
            }
            out.push_back(total);
        }
        return out;
    }
};
