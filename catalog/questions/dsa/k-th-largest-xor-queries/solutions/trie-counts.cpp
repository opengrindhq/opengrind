#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kthLargestXorQueries(vector<int>& kinds, vector<int>& xs, vector<int>& ks) {
        // Each value is a path of its 30 bits from node 1, highest first.
        // counts[node] is how many stored values pass through it.
        unordered_map<long long, int> counts;
        auto add = [&](long long value) {
            long long node = 1;
            counts[node]++;
            for (int bit = 29; bit >= 0; bit--) {
                node = node * 2 + ((value >> bit) & 1);
                counts[node]++;
            }
        };
        auto kth = [&](int k) {
            long long node = 1, value = 0;
            for (int level = 0; level < 30; level++) {
                // The 1 branch: its values are all larger than those in the 0 branch.
                long long right = node * 2 + 1;
                int rightCount = counts.count(right) ? counts[right] : 0;
                if (rightCount >= k) {
                    node = right;
                    value = value * 2 + 1;
                } else {
                    k -= rightCount;
                    node = right - 1;
                    value = value * 2;
                }
            }
            return value;
        };
        vector<int> outputs;
        for (size_t i = 0; i < kinds.size(); i++) {
            if (kinds[i] == 1) {
                add(xs[i]);
            } else {
                long long v = kth(ks[i]);
                long long result = (xs[i] ^ v) % 1000000007LL;
                outputs.push_back((int)result);
                add(result);
            }
        }
        return outputs;
    }
};
