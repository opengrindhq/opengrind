#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numTriplets(vector<int>& nums1, vector<int>& nums2) {
        return countTriplets(nums1, nums2) + countTriplets(nums2, nums1);
    }

private:
    int countTriplets(const vector<int>& squared, const vector<int>& pairs) {
        unordered_map<long long, int> products;  // product -> how many pairs of positions give it
        for (size_t j = 0; j < pairs.size(); j++) {
            for (size_t k = j + 1; k < pairs.size(); k++) {
                long long product = (long long)pairs[j] * pairs[k];
                products[product]++;
            }
        }
        int total = 0;
        for (int x : squared) {
            long long square = (long long)x * x;
            auto it = products.find(square);
            int ways = it == products.end() ? 0 : it->second;
            total += ways;
        }
        return total;
    }
};
