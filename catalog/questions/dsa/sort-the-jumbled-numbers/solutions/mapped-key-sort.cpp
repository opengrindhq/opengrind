#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortJumbled(vector<int>& mapping, vector<int>& nums) {
        int n = nums.size();
        auto mappedValue = [&](int x) {
            long long result = 0, place = 1;
            do {
                result += (long long)mapping[x % 10] * place;
                place *= 10;
                x /= 10;
            } while (x > 0);
            return result;
        };
        vector<long long> key(n);
        vector<int> order(n);
        for (int i = 0; i < n; i++) {
            key[i] = mappedValue(nums[i]);
            order[i] = i;
        }
        // stable_sort keeps numbers with equal keys in their input order.
        stable_sort(order.begin(), order.end(), [&](int a, int b) { return key[a] < key[b]; });
        vector<int> out(n);
        for (int i = 0; i < n; i++) out[i] = nums[order[i]];
        return out;
    }
};
