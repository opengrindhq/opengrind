#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double trimMean(vector<int>& arr) {
        vector<int> ordered = arr;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        int cut = n / 20;
        long long sum = 0;
        for (int i = cut; i < n - cut; i++) {
            sum += ordered[i];
        }
        return (double)sum / (n - 2 * cut);
    }
};
