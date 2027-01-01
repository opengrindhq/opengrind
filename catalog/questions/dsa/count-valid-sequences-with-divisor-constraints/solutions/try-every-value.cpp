#include <vector>
using namespace std;

class Solution {
    vector<int> filled;
    int n;

    bool fits(vector<int>& arr, int position, int value) {
        if (arr[position - 1] != -1 && arr[position - 1] != value) return false;
        for (int k = 1; k < position; k++) {
            if (position % k == 0 && value % k != filled[k]) return false;
        }
        return true;
    }

    long long fill(vector<int>& arr, int position) {
        if (position > n) return 1;
        long long count = 0;
        for (int value = 0; value < position; value++) {
            if (fits(arr, position, value)) {
                filled[position] = value;
                count += fill(arr, position + 1);
            }
        }
        filled[position] = -1;
        return count;
    }

public:
    int countNiceSequences(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        n = arr.size();
        filled.assign(n + 1, -1);
        long long total = fill(arr, 1);
        return (int)(total % MOD);
    }
};
