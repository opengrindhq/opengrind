#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortBiotonic(vector<int>& values) {
        int left = 0, right = (int)values.size() - 1;  // the head and the tail
        vector<int> result;
        result.reserve(values.size());
        while (left <= right) {
            int first = values[left];
            int last = values[right];
            // The waiting values still have one peak, so the smallest is at one of the two ends.
            if (first <= last) {
                result.push_back(first);
                left++;  // on to the next node
            } else {
                result.push_back(last);
                right--;  // back to the previous node
            }
        }
        return result;
    }
};
