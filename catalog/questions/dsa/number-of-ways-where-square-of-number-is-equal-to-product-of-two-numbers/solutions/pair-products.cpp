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
        unordered_map<long long, int> products;
        for (size_t j = 0; j < pairs.size(); j++) {
            for (size_t k = j + 1; k < pairs.size(); k++) {
                products[(long long)pairs[j] * pairs[k]]++;
            }
        }
        int total = 0;
        for (int x : squared) {
            auto it = products.find((long long)x * x);
            if (it != products.end()) total += it->second;
        }
        return total;
    }
};
