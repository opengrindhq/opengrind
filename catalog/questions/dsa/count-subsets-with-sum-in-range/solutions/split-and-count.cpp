#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubsets(vector<int>& values, int low, int high) {
        int half = (int)values.size() / 2;
        vector<long long> left = subsetSums(vector<int>(values.begin(), values.begin() + half));
        vector<long long> right = subsetSums(vector<int>(values.begin() + half, values.end()));
        sort(right.begin(), right.end());
        long long total = 0;
        for (long long s : left) {
            long long least = low - s, most = high - s;
            auto first = lower_bound(right.begin(), right.end(), least);
            auto past = upper_bound(right.begin(), right.end(), most);
            long long matches = past - first;
            total += matches;
        }
        return (int)total;
    }

    vector<long long> subsetSums(const vector<int>& items) {
        vector<long long> sums = {0};
        for (int x : items) {
            size_t m = sums.size();
            for (size_t i = 0; i < m; i++) sums.push_back(sums[i] + x);
        }
        return sums;
    }
};
