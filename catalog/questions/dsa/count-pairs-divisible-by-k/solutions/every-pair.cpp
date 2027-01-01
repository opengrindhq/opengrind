#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& arr, int k) {
        long long total = 0;
        int n = (int)arr.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long long pairSum = (long long)arr[i] + arr[j];
                long long over = pairSum % k; // how far the sum is past a multiple of k
                if (over == 0) {
                    total++;
                }
            }
        }
        return total;
    }
};
