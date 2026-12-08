#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSubsetSum(vector<int>& arr, int k) {
        size_t half = arr.size() / 2;
        vector<long long> left = sums(arr, 0, half, k);
        vector<long long> right = sums(arr, half, arr.size(), k);
        long long best = 0;
        int j = (int)right.size() - 1;
        for (long long a : left) {
            while (j >= 0 && a + right[j] > k) j--;
            if (j < 0) break;
            best = max(best, a + right[j]);
        }
        return (int)best;
    }

private:
    vector<long long> sums(const vector<int>& arr, size_t from, size_t to, int k) {
        vector<long long> out{0};
        for (size_t i = from; i < to; i++) {
            size_t count = out.size();
            for (size_t t = 0; t < count; t++) {
                long long s = out[t] + arr[i];
                if (s <= k) out.push_back(s);
            }
        }
        sort(out.begin(), out.end());
        return out;
    }
};
