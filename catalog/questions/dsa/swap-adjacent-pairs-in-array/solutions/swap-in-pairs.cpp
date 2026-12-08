#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> swapAdjacentPairs(vector<int>& arr) {
        for (size_t i = 0; i + 1 < arr.size(); i += 2) {
            swap(arr[i], arr[i + 1]);
        }
        return arr;
    }
};
