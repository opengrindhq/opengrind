#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortJumbled(vector<int>& mapping, vector<int>& nums) {
        int n = nums.size();
        auto mapped = [&](int x) {
            long long value = 0, place = 1;
            do {
                value += (long long)mapping[x % 10] * place;
                place *= 10;
                x /= 10;
            } while (x > 0);
            return value;
        };
        vector<long long> key(n);
        vector<int> indexes(n);
        for (int i = 0; i < n; i++) {
            key[i] = mapped(nums[i]);
            indexes[i] = i;
        }
        // stable_sort keeps numbers with equal new values in their input order.
        stable_sort(indexes.begin(), indexes.end(), [&](int a, int b) { return key[a] < key[b]; });
        vector<int> ordered(n);
        for (int i = 0; i < n; i++) ordered[i] = nums[indexes[i]];
        return ordered;
    }
};
