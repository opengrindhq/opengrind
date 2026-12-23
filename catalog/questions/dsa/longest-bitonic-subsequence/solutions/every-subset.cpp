#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestBitonicSubsequence(vector<int>& arr) {
        int n = arr.size();
        int best = 0;
        // Each bit of mask says whether that element is kept.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            vector<int> seq;
            for (int i = 0; i < n; i++)
                if (mask >> i & 1) seq.push_back(arr[i]);
            int size = seq.size();
            int k = 0;
            while (k + 1 < size && seq[k] < seq[k + 1]) k++; // climb as far as it rises
            while (k + 1 < size && seq[k] > seq[k + 1]) k++; // then go down as far as it falls
            if (k == size - 1) best = max(best, size);
        }
        return best;
    }
};
