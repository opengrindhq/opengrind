#include <vector>
using namespace std;

class Solution {
public:
    int xorSumOfAndPairs(vector<int>& arr1, vector<int>& arr2) {
        int result = 0;
        for (int a : arr1) {
            for (int b : arr2) {
                int product = a & b;
                result ^= product;
            }
        }
        return result;
    }
};
