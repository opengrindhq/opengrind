#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersectionOfThree(vector<int>& arr1, vector<int>& arr2, vector<int>& arr3) {
        size_t i = 0, j = 0, k = 0;
        vector<int> result;
        while (i < arr1.size() && j < arr2.size() && k < arr3.size()) {
            int a = arr1[i], b = arr2[j], c = arr3[k];
            if (a == b && b == c) {
                result.push_back(a);
                i++;
                j++;
                k++;
            } else {
                // A list with a larger front has no copy of the smallest left, so drop the smallest wherever it leads.
                int smallest = min(a, min(b, c));
                if (a == smallest) i++;
                if (b == smallest) j++;
                if (c == smallest) k++;
            }
        }
        return result;
    }
};
