#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long kthSmallestProduct(vector<int>& nums1, vector<int>& nums2, long long k) {
        vector<long long> products;
        for (int x : nums1) {
            for (int y : nums2) {
                products.push_back((long long)x * y);  // 64 bits: a product can reach 10^10
            }
        }
        vector<long long> inOrder = products;
        sort(inOrder.begin(), inOrder.end());
        long long position = k - 1;  // places are counted from 1, positions from 0
        return inOrder[position];
    }
};
