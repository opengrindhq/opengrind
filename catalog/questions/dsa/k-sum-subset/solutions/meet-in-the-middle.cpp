#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSubsetSum(vector<int>& arr, int k) {
        size_t half = arr.size() / 2;
        vector<long long> left = subsetSums(arr, 0, half, k);
        vector<long long> right = subsetSums(arr, half, arr.size(), k);
        long long best = 0;
        int j = (int)right.size() - 1;
        for (long long a : left) {
            // Too big with a is too big with every later left sum, so j never moves back up.
            while (j >= 0 && a + right[j] > k) j--;
            if (j < 0) break;
            long long total = a + right[j];
            best = max(best, total);
        }
        return (int)best;
    }

private:
    vector<long long> subsetSums(const vector<int>& arr, size_t from, size_t to, int k) {
        vector<long long> sums{0};
        for (size_t i = from; i < to; i++) {
            size_t count = sums.size();
            for (size_t t = 0; t < count; t++) {
                long long withX = sums[t] + arr[i];
                if (withX <= k) sums.push_back(withX);
            }
        }
        sort(sums.begin(), sums.end());
        return sums;
    }
};
