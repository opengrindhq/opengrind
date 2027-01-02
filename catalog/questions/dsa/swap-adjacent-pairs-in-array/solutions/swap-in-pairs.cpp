#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> swapAdjacentPairs(vector<int>& arr) {
        int stop = (int)arr.size() - 1;
        for (int i = 0; i < stop; i += 2) {
            swap(arr[i], arr[i + 1]);
        }
        return arr;
    }
};
