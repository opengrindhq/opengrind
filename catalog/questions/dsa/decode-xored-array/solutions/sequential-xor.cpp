#include <vector>

using namespace std;

class Solution {
public:
    vector<int> decode(vector<int>& encoded, int first) {
        vector<int> arr;
        arr.reserve(encoded.size() + 1);
        arr.push_back(first);
        for (int x : encoded) {
            // x is previous ^ element, so XORing it with previous leaves element.
            int previous = arr.back();
            int element = previous ^ x;
            arr.push_back(element);
        }
        return arr;
    }
};
