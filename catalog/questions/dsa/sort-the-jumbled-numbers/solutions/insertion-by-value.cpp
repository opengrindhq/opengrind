#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortJumbled(vector<int>& mapping, vector<int>& nums) {
        auto mapped = [&](int x) {
            long long value = 0, place = 1;
            do {
                value += mapping[x % 10] * place;
                place *= 10;
                x /= 10;
            } while (x > 0);
            return value;
        };
        vector<int> out;
        for (int x : nums) {
            long long value = mapped(x);
            int k = out.size();
            // Move left past every earlier number with a larger new value; equal new values stay put.
            while (k > 0 && mapped(out[k - 1]) > value) k--;
            out.insert(out.begin() + k, x);
        }
        return out;
    }
};
