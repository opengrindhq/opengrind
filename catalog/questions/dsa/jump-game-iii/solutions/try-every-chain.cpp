#include <initializer_list>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReach(vector<int>& arr, int start) {
        // A shortest chain never stands on a cell twice, so n - 1 jumps are enough.
        return follow(arr, start, (int)arr.size() - 1);
    }

private:
    bool follow(const vector<int>& arr, int i, int jumpsLeft) {
        if (arr[i] == 0) return true;
        if (jumpsLeft == 0) return false;
        for (int jump : {arr[i], -arr[i]}) {
            int j = i + jump;
            if (j >= 0 && j < (int)arr.size() && follow(arr, j, jumpsLeft - 1)) return true;
        }
        return false;
    }
};
